using System.ComponentModel.DataAnnotations;

namespace Patients.Models
{
    public class Patient
    {
        
        public int Id { get; set; }
        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Mobile { get; set; }
        public DateTime Birthdate { get; set; }= DateTime.UtcNow;
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
        public ICollection<Appointment> Appointments { get; set; } 
            = new List<Appointment>();
        

    }
}
