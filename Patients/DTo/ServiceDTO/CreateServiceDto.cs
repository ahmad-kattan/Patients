using System.ComponentModel.DataAnnotations;

namespace Patients.DTo.ServiceDTO
{
    public class CreateServiceDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public int EstimatedPrice { get; set; }
        [Required]
        public int EstimatedDuration { get; set; }
   
    }
}
