using System.ComponentModel.DataAnnotations;

namespace Patients.DTo.ScheduleDTO
{
    public class UpdateScheduleDto
    {
       
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        [Required]
        public string StartTime { get; set; }
        [Required]
        public string EndTime { get; set; }
    }
}
