using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo;
using Patients.DTo.AppointmentDTo;
using Patients.Interfaces;
using Patients.Models;
using Patients.Repositry;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using static Patients.Models.Enums;

namespace Patients.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IPatientRepositry _patientRepo;
        private readonly IDoctorServiceRepository _doctorServiceRepo;
        private readonly IDoctorRepositry _doctorRepo;
        private readonly IInvoiceRepository _invoiceRepo;
        private readonly IMapper _mapper;

        public AppointmentController(IAppointmentRepository appointmentRepo, IPatientRepositry patientRepo,
            IDoctorServiceRepository doctorServiceRepo, IDoctorRepositry doctorRepo,
            IMapper mapper, IInvoiceRepository invoiceRepo)
        {
            _appointmentRepo = appointmentRepo;
            _patientRepo = patientRepo;
            _doctorServiceRepo = doctorServiceRepo;
            _doctorRepo = doctorRepo;
            _mapper = mapper;
            _invoiceRepo = invoiceRepo;
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllAppointments([FromQuery] AppointmentFilterDto query)
        {
            if (User.IsInRole("Admin"))
            {
                var appointment = await _appointmentRepo.GetAppointments(query);
                var mapped = new PagedResultDto<AppointmentDto>
                {
                    TotalCount = appointment.TotalCount,
                    PageNumber = appointment.PageNumber,
                    PageSize = appointment.PageSize,
                    TotalPages = appointment.TotalPages,
                    Items = _mapper.Map<List<AppointmentDto>>(appointment.Items)
                };
                return Ok(mapped);
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.IsInRole("Doctor"))
            {
                var appointmentDoctor = await _appointmentRepo.GetAppointmentDoctorByUserId(userId);
                if (appointmentDoctor == null)
                    return NotFound();
                return Ok(_mapper.Map<List<AppointmentDto>>(appointmentDoctor));
            }
            var appointmentUser = await _appointmentRepo.GetAppointmentByUserId(userId);
            if (appointmentUser == null)
                return NotFound();
            return Ok(_mapper.Map<List<AppointmentDto>>(appointmentUser));
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("{appointmentId:int}")]
        public async Task<IActionResult> GetAppointmentById(int appointmentId)
        {
            if (!await _appointmentRepo.AppointmentExists(appointmentId))
                return NotFound();
            var appointment = await _appointmentRepo.GetAppointmentById(appointmentId);
            var result = _mapper.Map<AppointmentDto>(appointment);
            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("patient/{patientId:int}")]
        public async Task<IActionResult> GetAppointmentsByPatient(int patientId)
        {
            if (!await _patientRepo.PatientExists(patientId))
                return NotFound("Patient not found");
            var appointment = await _appointmentRepo.GetAppointmentsByPatient(patientId);
            var result = _mapper.Map<List<AppointmentDto>>(appointment);
            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("doctor/{doctorId:int}")]
        public async Task<IActionResult> GetAppointmentsByDoctor(int doctorId)
        {   
                if (!await _doctorRepo.DoctorExists(doctorId))
                    return NotFound("doctor not found");
                var appointment = await _appointmentRepo.GetAppointmentsByDoctor(doctorId);
                var result = _mapper.Map<List<AppointmentDto>>(appointment);
                return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            if (dto == null)
                return BadRequest();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!await _patientRepo.PatientExists(dto.PatientId))
                return NotFound("patient not found");
            if (!await _doctorServiceRepo.DoctorServiceExists(dto.DoctorServiceId))
                return NotFound("DoctorService not found");
            if (dto.EndAt <= dto.StartAt)
            {
                ModelState.AddModelError("", "EndAt must be greater than StartAt");
                return BadRequest(ModelState);
            }
            var doctorId = (await _doctorServiceRepo.GetDoctorServiceByID(dto.DoctorServiceId)).DoctorId;
            var conflict = await _appointmentRepo.HasAppointmentConflict(doctorId, dto.StartAt, dto.EndAt);
            if (conflict)
                return Conflict("Appointment conflicts with existing schedule");
            var appointmentMap = _mapper.Map<Appointment>(dto);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!User.IsInRole("Admin") && User.IsInRole("Doctor"))
                appointmentMap.UserId = userId;
            if (!await _appointmentRepo.CreateAppointment(appointmentMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok("Successfully created");
        }
        [HttpPut("{appointmentId:int}")]
        public async Task<IActionResult> UpdateAppointment(int appointmentId, [FromBody] CreateAppointmentDto dto)
        {
            if (dto == null)
                return BadRequest();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!await _appointmentRepo.AppointmentExists(appointmentId))
                return NotFound();

            var appointment = await _appointmentRepo.GetAppointmentById(appointmentId);
            if (User.IsInRole("User") || User.IsInRole("Doctor") )
            {
                var userId=User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (appointment.UserId !=userId)
                    return Forbid();
            }
            _mapper.Map(dto, appointment);

            var doctorId = appointment.DoctorService.DoctorId;
            if (appointment.EndAt <= appointment.StartAt)
            {
                ModelState.AddModelError("", "EndAt must be greater than StartAt");
                return BadRequest(ModelState);
            }

            var conflict = await _appointmentRepo.HasAppointmentConflict(doctorId, appointment.StartAt, appointment.EndAt, appointmentId);
            if (conflict)
                return Conflict("Appointment conflicts with existing schedule");

            if (!await _appointmentRepo.UpdateAppointment(appointment))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
        [Authorize(Roles = "Doctor,Admin")]
        [HttpPut("{appointmentId}/status")]
        public async Task<IActionResult> UpdateStatus(int appointmentId,
       [FromBody] UpdateAppointmentStatusDto dto)
        {
            /*المسموح:
            Pending → Confirmed
            Pending → Cancelled
            Confirmed → Completed
            Confirmed → Cancelled**/
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
         var appointment= await _appointmentRepo.GetAppointmentWithDoctorService(appointmentId);
            if (appointment == null)
                return NotFound("Appointment not found");
            if(User.IsInRole("Doctor"))
            {
                if (userId != appointment.DoctorService.Doctor.UserId)
                    return Forbid();

            }
            if (appointment.Status == AppointmentStatus.Completed ||
                appointment.Status == AppointmentStatus.Cancelled)
                return BadRequest("Cannot change finalized appointment");
            if (appointment.Status == AppointmentStatus.Pending && dto.Status == AppointmentStatus.Completed)
                return BadRequest("Must approve appointment first");
            if (appointment.Status==AppointmentStatus.Pending &&
                dto.Status == AppointmentStatus.Confirmed)
            {
                appointment.Status = AppointmentStatus.Confirmed;
                var exists = await _invoiceRepo
                .InvoiceExistsForAppointment(appointment.Id);

                if (!exists)
                {
                    var invoice = new Invoice
                    {
                        AppointmentId = appointment.Id,
                        Amount = appointment.DoctorService.Service.EstimatedPrice
                    };

                    await _invoiceRepo.CreateInvoice(invoice);
                }
            }
            else if (appointment.Status == AppointmentStatus.Pending && 
                dto.Status==AppointmentStatus.Cancelled)
            {
                appointment.Status=AppointmentStatus.Cancelled;
            }
            else if (appointment.Status == AppointmentStatus.Confirmed && 
                dto.Status == AppointmentStatus.Cancelled)
            {
                appointment.Status = AppointmentStatus.Cancelled;
            }
            else if (appointment.Status == AppointmentStatus.Confirmed &&
                dto.Status == AppointmentStatus.Completed)
            {
                appointment.Status = AppointmentStatus.Completed;
            }
            else
            {
                return BadRequest("Invalid status transition");
            }           
            await _appointmentRepo.UpdateAppointment(appointment);
            return NoContent();

        }
        [HttpDelete("{appointmentId:int}")]
        public async Task<IActionResult> DeleteAppointment(int appointmentId)
        {
            if (!await _appointmentRepo.AppointmentExists(appointmentId))
                return NotFound();

            var appointment = await _appointmentRepo.GetAppointmentById(appointmentId);
            if (User.IsInRole("User"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (appointment.UserId != userId)
                    return Forbid();
            }
            if (!await _appointmentRepo.DeleteAppointment(appointment))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
