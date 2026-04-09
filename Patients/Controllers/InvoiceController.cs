using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo;
using Patients.DTo.InvoicDTO;
using Patients.Interfaces;
using Patients.Models;
using static Patients.Models.Enums;

namespace Patients.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceRepository _invoiceRepo;
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IMapper _mapper;

        public InvoiceController(IInvoiceRepository invoiceRepo,
            IAppointmentRepository appointmentRepo, IMapper mapper)
        {
            _invoiceRepo = invoiceRepo;
            _appointmentRepo = appointmentRepo;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetInvoices([FromQuery] InvoicFilterDto query)
        {
            var result=await _invoiceRepo.GetInvoices(query);
            var mapped = new PagedResultDto<InvoicDto>
            {
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Items = _mapper.Map<List<InvoicDto>>(result.Items)
            };
            return Ok(mapped);
        }

        [HttpGet("appointment/{appointmentId:int}")]
        public async Task<IActionResult> GetByAppointment(int appointmentId)
        {
            var invoic = await _invoiceRepo.GetByAppointmentId(appointmentId);
            if (invoic == null)
                return NotFound("Invoice not found");
            var invoicMap = _mapper.Map<InvoicDto>(invoic);
            return Ok(invoicMap);
        }
        [HttpPut("{invoiceId:int}/pay")]
        public async Task<IActionResult> PayInvoice(int invoiceId)
        {
            var invoice = await _invoiceRepo.GetById(invoiceId);

            if (invoice == null)
                return NotFound("Invoice not found");

            if (invoice.Status == InvoiceStatus.Paid)
                return BadRequest("Invoice already paid");

            invoice.Status = InvoiceStatus.Paid;

            await _invoiceRepo.UpdateInvoice(invoice);
            return NoContent();
        }

    }
}
