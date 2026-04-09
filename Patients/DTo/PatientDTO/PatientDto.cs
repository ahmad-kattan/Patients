using Patients.DTo.AppointmentDTo;
using Patients.Models;
using System.ComponentModel.DataAnnotations;

namespace Patients.DTo.PatientDTO
{
    public class PatientDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        public string? UserId { get; set; }
        public string UserName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Mobile { get; set; }
        public DateTime Birthdate { get; set; } 
        public DateTime CreatedAt { get; set; } 
        public ICollection<AppointmentDto> Appointments { get; set; }

    }
}
