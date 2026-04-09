using Microsoft.EntityFrameworkCore;
using Patients.Data;
using Patients.DTo;
using Patients.DTo.InvoicDTO;
using Patients.Interfaces;
using Patients.Models;

namespace Patients.Repositry
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateInvoice(Invoice invoice)
        {
            await _context.AddAsync(invoice);
            return await Save();
        }

        public async Task<Invoice?> GetByAppointmentId(int appointmentId)
        {
            return await _context.Invoices.Include(x => x.Appointment).
                FirstOrDefaultAsync(x=>x.AppointmentId==appointmentId);
        }

        public async Task<Invoice?> GetById(int id)
        {
            return await _context.Invoices.Include(x => x.Appointment)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PagedResultDto<Invoice>> GetInvoices(InvoicFilterDto query)
        {
            var invoic = _context.Invoices.AsNoTracking().Include(x=>x.Appointment).ThenInclude(x=>x.Patient)
                .Include(x=>x.Appointment).ThenInclude(x=>x.DoctorService).ThenInclude(x=>x.Service)
                .Include(x => x.Appointment).ThenInclude(x => x.DoctorService).ThenInclude(x => x.Doctor)
                .AsQueryable();
            if (query.Status.HasValue)
                invoic = invoic.Where(x => x.Status == query.Status);
            if (query.AppointmenId.HasValue)
                invoic = invoic.Where(x => x.AppointmentId == query.AppointmenId);
            if (query.Amount.HasValue)
                invoic=invoic.Where(x=>x.Amount>=query.Amount && x.Amount<=query.Amount+0.01m);
            if (query.FromDate.HasValue)
                invoic = invoic.Where(x => x.CreatedAt >= query.FromDate);
            if (query.ToDate.HasValue)
                invoic=invoic.Where(x=>x.CreatedAt <=query.ToDate);
            var totalCount = await invoic.CountAsync();
            switch (query.SortBy?.ToLower())
            {
                case "amount":
                    invoic = query.IsDecsending ?
                        invoic.OrderByDescending(x => x.Amount) :
                        invoic.OrderBy(x => x.Amount);
                    break;
                case "createdat":
                    invoic = query.IsDecsending ? 
                        invoic.OrderByDescending(x => x.CreatedAt) :
                        invoic.OrderBy(x => x.CreatedAt);
                    break;
                 default:
                    invoic = invoic.OrderByDescending(x => x.CreatedAt);
                    break;
            }
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            var data = await invoic.Skip(skipNumber).Take(query.PageSize).ToListAsync();
            return new PagedResultDto<Invoice>
            {
                TotalCount = totalCount,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
                Items = data
            };

        }

        public async Task<bool> InvoiceExistsForAppointment(int appointmentId)
        {
            return await _context.Invoices.AnyAsync(x => x.AppointmentId == appointmentId);
        }

        public async Task<bool> Save()
        {
            var saved = await _context.SaveChangesAsync();
            return saved > 0 ? true : false;
        }

        public async Task<bool> UpdateInvoice(Invoice invoice)
        {
            _context.Update(invoice);
            return await Save();
        }
    }
}
