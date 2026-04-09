namespace Patients.Models
{
    public class DoctorTimeoff
    {
        public int Id { get; set; }
        public string Reason { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
        public DateTime StartAte { get; set; }
        public DateTime EndAT { get; set; }
        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;


    }
}
