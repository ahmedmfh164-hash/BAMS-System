using System.Reflection.Metadata;

namespace BAMS.Domain.Entites
{
    public partial class Person
    {
       public int PersonId { get; set; }
       public string FirstName { get; set; }
       public string LastName { get; set; }
       public string Email { get; set; }
       public string PhoneNumber { get; set; }
       public string? Address { get; set; }

        public virtual User User { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual Customer Customer { get; set; }

    }
}
