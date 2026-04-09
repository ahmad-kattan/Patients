using Patients.Models;
using static Patients.Models.Enums;

namespace Patients.DTo.InvoicDTO
{
    public class InvoicDto
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public decimal Amount { get; set; }
        public InvoiceStatus Status { get; set; } 
        public DateTime CreatedAt { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string ServiceName { get; set; }
    }
}
