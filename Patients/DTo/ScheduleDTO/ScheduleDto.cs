using Patients.Models;

namespace Patients.DTo.ScheduleDTO
{
    public class ScheduleDto
    {
        public int ID { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string? UserId { get; set; }
        public string UserName { get; set; }
        public Doctor doctor { get; set; }
        public string DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
