using Patients.Models;

namespace Patients.DTo.TimeoffsDTO
{
    public class TimeoffsDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string? UserId { get; set; }
        public string UserName { get; set; }
        public string Reason { get; set; }
        public DateTime StartAte { get; set; }
        public DateTime EndAT { get; set; }

    }
}
