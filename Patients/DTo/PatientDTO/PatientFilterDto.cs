namespace Patients.DTo.PatientDTO
{
    public class PatientFilterDto
    {
        public int? patientId { get; set; } = null;
        public string? PatientName { get; set; } = null;
        public DateTime? FromDate { get; set; } = null;
        public DateTime? ToDate { get; set; } = null;
        public string? SortBy { get; set; } = null;
        public bool IsDecsending { get; set; } = false;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }
}
