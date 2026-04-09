namespace Patients.Models
{
    public class DoctorService
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
        public int ServiceId { get; set; }
        public Service Service { get; set; }
        public ICollection<Appointment> Appointments { get; set; } 
            =new List<Appointment>();

        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;

    }
}
