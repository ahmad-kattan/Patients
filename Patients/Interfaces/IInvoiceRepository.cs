using Patients.DTo;
using Patients.DTo.InvoicDTO;
using Patients.Models;

namespace Patients.Interfaces
{
    public interface IInvoiceRepository
    {
        public Task<PagedResultDto<Invoice>> GetInvoices(InvoicFilterDto query);
        public Task<Invoice?> GetById(int id);
        public Task<Invoice?> GetByAppointmentId(int appointmentId);
        public Task<bool> InvoiceExistsForAppointment(int appointmentId);
        public Task<bool> CreateInvoice(Invoice invoice);
        public Task<bool> UpdateInvoice(Invoice invoice);
        public Task<bool> Save();
    }
}
