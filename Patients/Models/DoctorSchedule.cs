namespace Patients.Models
{
    public class DoctorSchedule
    {
        public int ID { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;


    }
}
