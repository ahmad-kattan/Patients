using System.ComponentModel.DataAnnotations;

namespace Patients.DTo.DoctorDTo
{
    public class DoctorDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        public string? UserId { get; set; }
        public string UserName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Specialization { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
