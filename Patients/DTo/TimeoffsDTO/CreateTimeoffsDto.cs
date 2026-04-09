using Patients.Models;

namespace Patients.DTo.TimeoffsDTO
{
    public class CreateTimeoffsDto
    {
        public string Reason { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartAte { get; set; }
        public DateTime EndAT { get; set; }
    }
}
