using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo;
using Patients.DTo.AppointmentDTo;
using Patients.DTo.DoctorDTo;
using Patients.DTo.PatientDTO;
using Patients.Interfaces;
using Patients.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Numerics;
using System.Security.Claims;

namespace Patients.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepositry _patientRepositry;
        private readonly IMapper _mapper;

        public PatientController(IPatientRepositry patientRepositry, IMapper mapper)
        {
            _patientRepositry = patientRepositry;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PatientFilterDto query)
        {
            if(User.IsInRole("Admin"))
            {
                var Patient = await _patientRepositry.GetPatients(query);
                var mapped = new PagedResultDto<PatientDto>
                {
                    PageNumber = Patient.PageNumber,
                    PageSize = Patient.PageSize,
                    TotalCount = Patient.TotalCount,
                    TotalPages = Patient.TotalPages,
                    Items = _mapper.Map<List<PatientDto>>(Patient.Items)
                };
                return Ok(mapped);
            }
            var userId=GetUserId();
            var patient=await _patientRepositry.GetpatienByUserId(userId);
            if (patient == null)
                return NotFound();
            return Ok(_mapper.Map<PatientDto>(patient));

            //var Patient = await _patientRepositry.GetPatients(query);
            //var mapped = new PagedResultDto<PatientDto>
            //{
            //    PageNumber = Patient.PageNumber,
            //    PageSize = Patient.PageSize,
            //    TotalCount = Patient.TotalCount,
            //    TotalPages = Patient.TotalPages,
            //    Items = _mapper.Map<List<PatientDto>>(Patient.Items)
            //};
            //return Ok(mapped);
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("{PatientId:int}")]
        public async Task<IActionResult> GetPatientById(int PatientId)
        {
            if (!await _patientRepositry.PatientExists(PatientId))
                return NotFound();
            var patient = _mapper.Map<PatientDto>(await _patientRepositry.GetPatient(PatientId));
            return Ok(patient);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("{patientId:int}/appointments")]
        public async Task<IActionResult> GetAppointmentPatientId(int patientId)
        {
            if (!await _patientRepositry.PatientExists(patientId))
                return NotFound();
            var appointment = _mapper.Map<List<AppointmentDto>>
                (await _patientRepositry.GetAppointmentPatient(patientId));

            return Ok(appointment);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePatient(CreatePatientDto createPatientDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (createPatientDto is null)
                return BadRequest();
            if (await _patientRepositry.PatientNameExistsAsync(createPatientDto.Name))
            {
                ModelState.AddModelError("", "Patient already exists");
                return StatusCode(422, ModelState);
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _patientRepositry.GetpatienByUserId(userId);
            if (exists != null)
                return BadRequest("Patient already exists for this user");
            var patientMap = _mapper.Map<Patient>(createPatientDto);
            if (!User.IsInRole("Admin"))
                patientMap.UserId=userId;
            if (!await _patientRepositry.CreatePatient(patientMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok("Successfully created");

        }
        [HttpPut("{patientId:int}")]
        public async Task<IActionResult> UpdatePatient(int patientId,[FromBody]CreatePatientDto updatePatient)
        {
            if (updatePatient is null)
                return BadRequest(ModelState);
            if (!await _patientRepositry.PatientExists(patientId))
                return NotFound();
            if (await _patientRepositry.PatientNameExistsAsync(updatePatient.Name))
            {
                ModelState.AddModelError("", "Patient already exists");
                return StatusCode(422, ModelState);
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var patient = await _patientRepositry.GetPatient(patientId);
            if (User.IsInRole("User"))
            {
                var userId = GetUserId();
                if (patient.UserId != userId)
                    return Forbid();
            }
            _mapper.Map(updatePatient, patient);
            if (!await _patientRepositry.UpdatePatient(patient))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
        [HttpDelete("{patientId:int}")]
        public async Task<IActionResult> DeletePatient(int patientId)
        {
            if (!await _patientRepositry.PatientExists(patientId))
                return NotFound();
            var Delpatient = await _patientRepositry.GetPatient(patientId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (User.IsInRole("User"))
            {
                var userId = GetUserId();
                if (Delpatient.UserId != userId)
                    return Forbid();
            }
            if (! await _patientRepositry.DeletePatient(Delpatient))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();

        }
        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        }

    }
}
