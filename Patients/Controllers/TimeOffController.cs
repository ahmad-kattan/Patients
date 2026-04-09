using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo.ScheduleDTO;
using Patients.DTo.TimeoffsDTO;
using Patients.Interfaces;
using Patients.Models;
using Patients.Repositry;
using System.Security.Claims;

namespace Patients.Controllers
{
    [Authorize(Roles ="Admin,Doctor")]
    [Route("api/[controller]")]
    [ApiController]
    public class TimeOffController : ControllerBase
    {
        private readonly IDoctorTimeoffRepositry _doctorTimeoffRepositry;
        private readonly IDoctorRepositry _doctorRepositry;
        private readonly IMapper _mapper;

        public TimeOffController(IDoctorTimeoffRepositry doctorTimeoffRepositry,
            IDoctorRepositry doctorRepositry, IMapper mapper)
        {
            _doctorTimeoffRepositry = doctorTimeoffRepositry;
            _doctorRepositry = doctorRepositry;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllDoctorTimeOff()
        {
            if (User.IsInRole("Admin"))
            {
                var doctorTimeOff = _mapper.Map<List<TimeoffsDto>>(await _doctorTimeoffRepositry.GetDoctorTimeoffs());
                return Ok(doctorTimeOff);
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctorTimeOffUser = await _doctorTimeoffRepositry.GetDoctorTimeoffByUserId(userId);
            return Ok(_mapper.Map<TimeoffsDto>(doctorTimeOffUser));

        }
        [Authorize(Roles = "Admin")]
        [HttpGet("{timeoffId:int}")]
        public async Task<IActionResult> GetDoctotTimeOffById(int timeoffId)
        {
            if (!await _doctorTimeoffRepositry.DoctorTimeoffExists(timeoffId))
                return NotFound();
            var doctorTimeoff = _mapper.Map<TimeoffsDto>(await _doctorTimeoffRepositry.GetDoctorTimeoff(timeoffId));
            return Ok(doctorTimeoff);
        }
        [HttpPost]
        public async Task<IActionResult> CreateDoctorTimeoff([FromBody] CreateTimeoffsDto createTimeoffsDto)
        {
            if (createTimeoffsDto is null)
                return BadRequest();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!await _doctorRepositry.DoctorExists(createTimeoffsDto.DoctorId))
            {
                ModelState.AddModelError("", "Doctor not found");
                return NotFound(ModelState);

            }
            if (createTimeoffsDto.EndAT <= createTimeoffsDto.StartAte)
            {
                ModelState.AddModelError("", "End must be greater than Start");
                return BadRequest(ModelState);
            }
            var hasConflict = await _doctorTimeoffRepositry.HasTimeoffConflict(createTimeoffsDto.DoctorId,
                createTimeoffsDto.StartAte, createTimeoffsDto.EndAT);

            if (hasConflict)
                return Conflict("TimeOff conflicts with existing one");

            var DoctorTimeoffMap = _mapper.Map<DoctorTimeoff>(createTimeoffsDto);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.IsInRole("Doctor"))
            {
                if (userId != DoctorTimeoffMap.Doctor.UserId)
                    return Forbid();
            }
            if (!User.IsInRole("Admin"))
                DoctorTimeoffMap.UserId = userId;

            if (!await _doctorTimeoffRepositry.CreateDoctorTimeoff(DoctorTimeoffMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok("Successfully created");
        }

        [HttpPut("{timeOffId:int}")]
        public async Task<IActionResult> UpdateDoctorTimeOff(int timeOffId,
            [FromBody] UpdateTimeoffsDto updateTimeoffsDto)
        {
            if (updateTimeoffsDto is null)
                return BadRequest(ModelState);
            if (!await _doctorTimeoffRepositry.DoctorTimeoffExists(timeOffId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var DoctortimeOffMap = await _doctorTimeoffRepositry.GetDoctorTimeoff(timeOffId);
            _mapper.Map(updateTimeoffsDto, DoctortimeOffMap);
            if (User.IsInRole("Doctor"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != DoctortimeOffMap.UserId)
                    return Forbid();
            }

            if (updateTimeoffsDto.EndAT <= updateTimeoffsDto.StartAte)
            {
                ModelState.AddModelError("", "End must be greater than Start");
                return BadRequest(ModelState);
            }
           
            var hasConflict = await _doctorTimeoffRepositry.HasTimeoffConflict(DoctortimeOffMap.DoctorId,
              DoctortimeOffMap.StartAte, DoctortimeOffMap.EndAT, timeOffId);

            if (hasConflict)
                return Conflict("TimeOff conflicts with existing one");
            if (!await _doctorTimeoffRepositry.UpdateDoctorTimeoff(DoctortimeOffMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
        [HttpDelete("{timeOffId:int}")]
        public async Task<IActionResult> DeleteTimeoffDoctor(int timeOffId)
        {
            if (!await _doctorTimeoffRepositry.DoctorTimeoffExists(timeOffId))
                return NotFound();
            var DelDoctorTimeoff = await _doctorTimeoffRepositry.GetDoctorTimeoff(timeOffId);
            if (User.IsInRole("Doctor"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != DelDoctorTimeoff.UserId)
                    return Forbid();
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _doctorTimeoffRepositry.DeleteDoctorTimeoff(DelDoctorTimeoff))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();

        }
    }
}
