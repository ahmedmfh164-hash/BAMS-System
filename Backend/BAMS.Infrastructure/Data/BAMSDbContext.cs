using Microsoft.EntityFrameworkCore;
using BAMS.Domain.Entites;
using BAMS.Domain.Entities;

namespace BAMS.Infrastructure.Data
{
   public partial class BAMSDbContext:DbContext
    {

          public BAMSDbContext(DbContextOptions<BAMSDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Person> People { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<WorkingHour> WorkingHours { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<Permission> Permissions { get; set; }
        public virtual DbSet<RolePermission> RolePermissions { get; set; }
   
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
    
            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasIndex(e => e.PersonId, "IX_People_PersonId");

            });

      
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.UserId, "IX_Users_UserId");
                entity.HasIndex(e => e.PersonId, "IX_Employees_PersonId");
                entity.HasIndex(e => e.Status, "IX_Users_Status");
                entity.HasIndex(e => e.RoleId, "IX_Users_RoleId");

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");
               
       
                entity.HasOne(d => d.People)
                      .WithOne(p => p.User)
                      .HasForeignKey<User>(d => d.PersonId)
                      .HasConstraintName("FK_Users_People");

                entity.HasOne(d => d.Role)
                      .WithMany(p => p.Users)
                      .HasForeignKey(d => d.RoleId)
                      .HasConstraintName("FK_Users_Roles");
            });

     
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasIndex(e => e.EmployeeId, "IX_Employees_EmployeeId");

                entity.HasIndex(e => e.PersonId, "IX_Employees_PersonId");

                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");

                entity.Property(e => e.Salary)
                      .HasColumnType("decimal(10, 2)");

                entity.HasOne(d => d.People)
                      .WithOne(p => p.Employee)
                      .HasForeignKey<Employee>(d => d.PersonId)
                      .HasConstraintName("FK_Employees_People");
            });

        
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasIndex(e => e.CustomerId, "IX_Customers_CustomerId");
                entity.HasIndex(e => e.PersonId, "IX_Employees_PersonId");
            
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");

                entity.HasOne(d => d.People)
                      .WithOne(p => p.Customer)
                      .HasForeignKey<Customer>(d => d.PersonId)
                      .HasConstraintName("FK_Customers_People");
            });

     
            modelBuilder.Entity<Role>(entity =>
            {

                entity.HasMany(d => d.Users)
                      .WithOne(p => p.Role)
                      .HasForeignKey(u => u.RoleId)
                      .HasConstraintName("FK_Users_Roles");
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.HasIndex(e => e.ServiceId, "IX_Services_ServiceId");

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");
               
                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);

          
            });

             modelBuilder.Entity<WorkingHour>(entity =>
            {
                entity.HasIndex(e => e.WorkingHourId, "IX_WorkingHours_WorkingHourId");
                entity.HasIndex(e => e.EmployeeId, "IX_WorkingHours_EmployeeId");

                entity.Property(e => e.StartDate)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");
               
                   entity.Property(e => e.EndDate)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");
       
                  entity.Property(e => e.IsAvailable)
                      .HasDefaultValue(true);

                entity.HasOne(d => d.Employee)
                      .WithMany(p => p.WorkingHours)
                      .HasForeignKey(w => w.EmployeeId)
                      .HasConstraintName("FK_WorkingHours_Employees");
            });

             modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasIndex(e => e.AppointmentId, "IX_Appointments_AppointmentId");
                entity.HasIndex(e => e.ServiceId, "IX_Appointments_ServiceId");
                entity.HasIndex(e => e.CustomerId, "IX_Appointments_CustomerId");
                entity.HasIndex(e => e.EmployeeId, "IX_Appointments_EmployeeId");
              
                entity.Property(e => e.StartDate)
                      .HasDefaultValueSql("(getdate())")
                      .HasColumnType("datetime");
               
                entity.HasOne(d => d.Service)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(a => a.ServiceId)
                      .HasConstraintName("FK_Appointments_Services");

                 entity.HasOne(d => d.Employee)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(a => a.EmployeeId)
                      .HasConstraintName("FK_Appointments_Employees");

                 entity.HasOne(d => d.Customer)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(a => a.CustomerId)
                      .HasConstraintName("FK_Appointments_Customers");
            });

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.HasIndex(e => e.PermissionId, "IX_Permissions_PermissionId");
            });

            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.HasKey(e => new
                {
                    e.PermissionId,
                    e.RoleId
                });

                entity.HasIndex(e => e.PermissionId, "IX_RolePermissions_PermissionId");
                entity.HasIndex(e => e.RoleId, "IX_RolePermissions_RoleId");

                entity.Property(e => e.FullControl)
                      .HasDefaultValueSql("(1)")
                      .HasColumnType("bit");

                 entity.HasOne(d => d.Role)
                      .WithMany(p => p.RolePermissions)
                      .HasForeignKey(a => a.RoleId)
                      .HasConstraintName("FK_RolePermissions_Roles");

                  entity.HasOne(d => d.Permission)
                      .WithMany(p => p.RolePermissions)
                      .HasForeignKey(a => a.PermissionId)
                      .HasConstraintName("FK_RolePermissions_Permissions");
               
            });
       
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    }
}
