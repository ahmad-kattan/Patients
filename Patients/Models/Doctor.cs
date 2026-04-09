using System.ComponentModel.DataAnnotations;

namespace Patients.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;
        [EmailAddress]
        public string Email { get; set; }
        public string Specialization { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;

        public ICollection<DoctorService> DoctorServices { get; set; }
            = new List<DoctorService>();
        public ICollection<DoctorSchedule> DoctorSchedules { get; set; }
            = new List<DoctorSchedule>();
        public ICollection<DoctorTimeoff> DoctorTimeoffs { get; set; }
            = new List<DoctorTimeoff>();
        //public string AppuserId { get; set; }
        //public AppUser AppUser { get; set; }

    }
}
