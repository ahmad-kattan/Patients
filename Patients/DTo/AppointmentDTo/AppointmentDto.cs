using Patients.Models;
using static Patients.Models.Enums;

namespace Patients.DTo.AppointmentDTo
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int DoctorServiceId { get; set; }
        public string DoctorName { get; set; }
        public string ServiceName { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public AppointmentStatus Status { get; set; } 
        public bool IsApproved { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; }
        public int? MedicalRecordId { get; set; }
        public int? InvoiceId { get; set; }
    }
}
