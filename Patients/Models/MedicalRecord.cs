namespace Patients.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;

    }
}
