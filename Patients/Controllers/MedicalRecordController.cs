using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo.MedicalRecordDTo;
using Patients.Interfaces;
using Patients.Models;
using static Patients.Models.Enums;

namespace Patients.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalRecordController : ControllerBase
    {
        private readonly IMedicalRecordRepository _medicalRecordRepo;
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointmentRepo;

        public MedicalRecordController(IAppointmentRepository appointmentRepository
            , IMedicalRecordRepository medicalRecordRepo, IMapper mapper)
        {
            _medicalRecordRepo = medicalRecordRepo;
            _mapper = mapper;
            _appointmentRepo=appointmentRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllMedicalRecord()
        {
            var medical = await _medicalRecordRepo.GetAll();
            var medicalMap = _mapper.Map<List<MedicalRecordDto>>(medical);
            return Ok(medicalMap);
        }
        [HttpGet("{medicalRecordId:int}")]
        public async Task<IActionResult> GetmedicalRecordId(int medicalRecordId)
        {
            if (!await _medicalRecordRepo.MedicalRecordExists(medicalRecordId))
                return NotFound();
            var medical = await _medicalRecordRepo.GetById(medicalRecordId);
            var medicalMap = _mapper.Map<MedicalRecordDto>(medical);
            return Ok(medicalMap);
        }
        [HttpGet("appointment/{appointmentId:int}")]
        public async Task<IActionResult> GetmedicalRecordbyIdappointment(int appointmentId)
        {
            if (!await _appointmentRepo.AppointmentExists(appointmentId))
                return NotFound("not found appointmentId ");
            var medical = await _medicalRecordRepo.GetByAppointmentId(appointmentId);
            var medicalMap = _mapper.Map<MedicalRecordDto>(medical);
            return Ok(medicalMap);
        }
        [HttpPost]
        public async Task<IActionResult> CreateMedicalRecord(CreateMedicalRecordDto dto)
        {
            if (dto is null)
                return BadRequest();
            if (!ModelState.IsValid)
                return BadRequest();
            if (!await _appointmentRepo.AppointmentExists(dto.AppointmentId))
            {
                return NotFound("not found appointmentId");
            }
            var exsit = await _medicalRecordRepo.GetByAppointmentId(dto.AppointmentId);
            if (exsit is not null)
                return BadRequest("Medical record already exists for this appointment");

            var appointment= await _appointmentRepo.GetAppointmentById(dto.AppointmentId);
            if (appointment.Status != AppointmentStatus.Completed)
                return BadRequest("Medical record can be added only after appointment is completed");
            var medicalMap=_mapper.Map<MedicalRecord>(dto);
            if(!await _medicalRecordRepo.CreateMedicalRecord(medicalMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok("Successfully created");
        }
        [HttpPut("{medicalRecordId:int}")]
        public async Task<IActionResult> UpdateMedicalRecord(int medicalRecordId, CreateMedicalRecordDto dto)
        {
            if (dto is null)
                return BadRequest();
            if (!ModelState.IsValid)
                return BadRequest();
            if (!await _appointmentRepo.AppointmentExists(dto.AppointmentId))
                return NotFound("not found appointmentId");
            var updateMedical = await _medicalRecordRepo.GetById(medicalRecordId);
            if (updateMedical == null)
                return NotFound("Medical record not found");
            _mapper.Map(dto, updateMedical);
            if (!await _medicalRecordRepo.UpdateMedicalRecord(updateMedical))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
        [HttpDelete("{medicalRecordId:int}")]
        public async Task<IActionResult> DeleteMedicalRecord(int medicalRecordId)
        {
            if (!await _medicalRecordRepo.MedicalRecordExists(medicalRecordId))
                return NotFound();

            var medical = await _medicalRecordRepo.GetById(medicalRecordId);
            if (!await _medicalRecordRepo.DeleteMedicalRecord(medical))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }






    }
}
