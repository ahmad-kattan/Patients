using System.ComponentModel.DataAnnotations;

namespace Patients.DTo.ServiceDTO
{
    public class ServiceDto
    {
        [Required]
        public int Id { get; set; }
        [Required]

        public string Name { get; set; }
        public string? UserId { get; set; }
        public string UserName { get; set; }
        [Required]

        public int EstimatedPrice { get; set; }
        [Required]
        public int EstimatedDuration { get; set; }
        public DateTime CreatedAt { get; set; } 
        public DateTime UpdateAt { get; set; }
    }
}
