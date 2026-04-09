using System.ComponentModel.DataAnnotations;

namespace Patients.DTo.ScheduleDTO
{
    public class CreateScheduleDto
    {
        [Required]
        public int DoctorId { get; set; }
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public string StartTime { get; set; }
        [Required]
        public string EndTime { get; set; }
    }
}
