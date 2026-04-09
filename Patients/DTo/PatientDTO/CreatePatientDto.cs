using System.ComponentModel.DataAnnotations;

namespace Patients.DTo.PatientDTO
{
    public class CreatePatientDto
    {
        [Required]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Mobile { get; set; }
        public DateTime Birthdate { get; set; }

    }
}
