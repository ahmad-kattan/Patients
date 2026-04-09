using System.ComponentModel.DataAnnotations;

namespace Patients.DTo.DoctorDTo
{
    public class CreateDoctorDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Specialization { get; set; }
    }
}
