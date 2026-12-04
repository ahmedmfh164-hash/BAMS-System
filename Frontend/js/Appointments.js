document.addEventListener("DOMContentLoaded", () => {
    LoadAppointments();
});

async function LoadAppointments() {
    const response = await fetch("https://localhost:7240/api/Appointments");


    if (!response.ok) {
        console.error("Failed to load appointments");
        return;
    }

    const appointments = await response.json();

    const tableBody = document.getElementById("appointments-table-body");

    tableBody.innerHTML = "";

    appointments.forEach((appointment, index) => {

        const [datePart,timePart]=appointment.startDate.split('T');
        const [year,mounth,day]=datePart.split('-');
        const formattedDate = `${day}/${mounth}/${year}`;
        const formattedTime = timePart.substring(0,5);
        const row = document.createElement("tr");

        const statusClass = appointment.status === "Confirmed" ? "status-confirmed" : appointment.status === "Pending" ? "status-pending" :appointment.status=="Cancelled"? "status-cancelled":"status-unknown";
        const status = appointment.status?.toLowerCase() ?? "";
        const statusBadge = `<span class="status ${statusClass}">${appointment.status}</span>`;

        row.innerHTML = `
            <td><span class="cell-content">${index + 1}</span></td>
            <td><span class="cell-content">${appointment.customerName}</span></td>
            <td><span class="cell-content">${appointment.serviceName}</span></td>
            <td><span class="cell-content">${appointment.employeeName}</span></td>
            <td><span class="cell-content">${formattedDate} - ${formattedTime}</span></td>
            <td>${statusBadge}</td>
        `;

        tableBody.appendChild(row);
    });
}