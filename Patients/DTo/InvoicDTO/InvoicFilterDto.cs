using static Patients.Models.Enums;

namespace Patients.DTo.InvoicDTO
{
    public class InvoicFilterDto
    {
        public int? AppointmenId { get; set; }
        public decimal? Amount { get; set; }
        public InvoiceStatus? Status { get; set; } = null;
        public DateTime? FromDate { get; set; } = null;
        public DateTime? ToDate { get; set; } = null;
        public string? SortBy { get; set; } = null;
        public bool IsDecsending { get; set; } = false;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }
}
