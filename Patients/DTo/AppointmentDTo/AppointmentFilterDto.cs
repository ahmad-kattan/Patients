using static Patients.Models.Enums;

namespace Patients.DTo.AppointmentDTo
{
    public class AppointmentFilterDto
    {
        public AppointmentStatus? Status { get; set; } = null;
        public string? doctorName { get; set; } = null;
        public string? patientName { get; set; } = null;
        public DateTime? FromDate { get; set; } = null;
        public DateTime? ToDate { get; set; } = null;
        public string? SortBy { get; set; } = null;
        public bool IsDecsending { get; set; } = false;
        public int pageNumber { get; set; } = 1;
        public int pageSize { get; set; } = 10;

    }
}
