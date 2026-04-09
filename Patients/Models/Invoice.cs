using static Patients.Models.Enums;

namespace Patients.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }
        public decimal Amount { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;
        public string? UserId { get; set; } = null;
        public AppUser? User { get; set; } = null;
    }
}
