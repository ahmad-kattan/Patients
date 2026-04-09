using Patients.Models;

namespace Patients.DTo.TimeoffsDTO
{
    public class UpdateTimeoffsDto
    {
        public string Reason { get; set; }
        public DateTime StartAte { get; set; }
        public DateTime EndAT { get; set; }
    }
}
