namespace Patients.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;
        public int  EstimatedPrice { get; set; }
        public int EstimatedDuration { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
        public DateTime UpdateAt { get; set; }
        public ICollection<DoctorService> doctorServices { get; set; }=
            new List<DoctorService>();
    }
}
