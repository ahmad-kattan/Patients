namespace Patients.Models
{
    public class Enums
    {
        public enum AppointmentStatus
        {
            Pending,
            Confirmed,
            Completed,
            Cancelled
        }
        public enum InvoiceStatus
        {
            Pending = 0,
            Paid = 1,
            Cancelled = 2,
            Refunded = 3
        }
    }
}
