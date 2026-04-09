using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo;
using Patients.DTo.AppointmentDTo;
using Patients.DTo.DoctorDTo;
using Patients.DTo.PatientDTO;
using Patients.DTo.ScheduleDTO;
using Patients.DTo.TimeoffsDTO;
using Patients.Interfaces;
using Patients.Models;
using Patients.Repositry;
using System.Numerics;
using System.Security.Claims;

namespace Patients.Controllers
{
    [Authorize(Roles ="Admin,Doctor")]
    
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorRepositry _doctorRepositry;
        private readonly IMapper _mapper;

        public DoctorController(IDoctorRepositry doctorRepositry, IMapper mapper)
        {
            _doctorRepositry = doctorRepositry;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllDoctors([FromQuery] DoctorFilterDto query)
        {
            if (User.IsInRole("Admin"))
            {
                var doctor = await _doctorRepositry.GetDoctors(query);
                var mapped = new PagedResultDto<DoctorDto>
                {
                    PageNumber = doctor.PageNumber,
                    PageSize = doctor.PageSize,
                    TotalCount = doctor.TotalCount,
                    TotalPages = doctor.TotalPages,
                    Items = _mapper.Map<List<DoctorDto>>(doctor.Items)
                };
                return Ok(mapped);
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctoruser = await _doctorRepositry.GetDoctorByUserId(userId);
            if (doctoruser == null)
                return NotFound();
            return Ok(_mapper.Map<DoctorDto>(doctoruser));


        }
        [Authorize(Roles ="Admin")]
        [HttpGet("{doctorId:int}")]
        public async Task<IActionResult> GetDoctotById(int doctorId)
        {
            if (!await _doctorRepositry.DoctorExists(doctorId))
                return NotFound();
            var doctor = _mapper.Map<DoctorDto>(await _doctorRepositry.GetDoctor(doctorId));
            return Ok(doctor);
        }
        [HttpGet("{doctorId:int}/schedule")]
        public async Task<IActionResult> GetScheduleDoctorId(int doctorId)
        {
            if (!await _doctorRepositry.DoctorExists(doctorId))
                return NotFound();
            if (User.IsInRole("Admin"))
            {
                var schedule = _mapper.Map<List<ScheduleDto>>
                    (await _doctorRepositry.GetDoctorSchedule(doctorId));

                return Ok(schedule);
            }
            var userId= User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctorschedule= await _doctorRepositry.GetDoctorByUserId(userId);
            if (doctorschedule.Id != doctorId)
            {
                return NotFound();
            }
            var schedule1 = _mapper.Map<List<ScheduleDto>>
                    (await _doctorRepositry.GetDoctorSchedule(doctorId));
            return Ok(schedule1);
        }
        [HttpGet("{doctorId:int}/timeoffs")]
        public async Task<IActionResult> GetTimeoffsDoctorId(int doctorId)
        {
            if (!await _doctorRepositry.DoctorExists(doctorId))
                return NotFound();
            if (User.IsInRole("Admin"))
            {
                var timeoffs = _mapper.Map<List<TimeoffsDto>>
                    (await _doctorRepositry.GetDoctorTimeOffs(doctorId));

                return Ok(timeoffs);
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctor = await _doctorRepositry.GetDoctorByUserId(userId);
            if (doctor.Id != doctorId)
            {
                return NotFound();
            }
            var timeoffUsers = _mapper.Map<List<TimeoffsDto>>
                    (await _doctorRepositry.GetDoctorTimeOffs(doctorId));
            return Ok(timeoffUsers);
        }
        [HttpPost]
        public async Task<IActionResult> CreateDoctor(CreateDoctorDto createDoctorDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (createDoctorDto is null)
                return BadRequest();
            if (await _doctorRepositry.DoctorNameExistsAsync(createDoctorDto.Name))
            {
                ModelState.AddModelError("", "Patient already exists");
                return StatusCode(422, ModelState);
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var DoctorMap = _mapper.Map<Doctor>(createDoctorDto);
            if (!User.IsInRole("Admin"))
                DoctorMap.UserId = userId;
            if (!await _doctorRepositry.CreateDoctor(DoctorMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok("Successfully created");

        }
        [HttpPut("{DoctorId:int}")]
        public async Task<IActionResult> UpdateDoctor(int DoctorId, [FromBody] CreateDoctorDto updateDoctor)
        {
            if (updateDoctor is null)
                return BadRequest(ModelState);
            if (!await _doctorRepositry.DoctorExists(DoctorId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var doctor = await _doctorRepositry.GetDoctor(DoctorId);
            if (User.IsInRole("Doctor"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != doctor.UserId)
                    return Forbid();
            }
            _mapper.Map(updateDoctor, doctor);
            if (!await _doctorRepositry.UpdateDoctor(doctor))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
        [HttpDelete("{DoctorId:int}")]
        public async Task<IActionResult> DeleteDoctor(int DoctorId)
        {
            if (!await _doctorRepositry.DoctorExists(DoctorId))
                return NotFound();
            var DelDoctor = await _doctorRepositry.GetDoctor(DoctorId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (User.IsInRole("Doctor"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != DelDoctor.UserId)
                    return Forbid();
            }

            if (!await _doctorRepositry.DeleteDoctor(DelDoctor))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();

        }
    }
}
