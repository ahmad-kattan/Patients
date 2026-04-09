using static Patients.Models.Enums;

namespace Patients.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int DoctorServiceId { get; set; }
        public DoctorService DoctorService { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public AppointmentStatus Status { get; set; }= AppointmentStatus.Pending;
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public MedicalRecord? MedicalRecord { get; set; }
        public Invoice? Invoice { get; set; }
        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;

    }
}
