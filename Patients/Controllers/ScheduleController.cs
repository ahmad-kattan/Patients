using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo.DoctorDTo;
using Patients.DTo.ScheduleDTO;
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
    public class ScheduleController : ControllerBase
    {
        private readonly IDoctorScheduleRepositry _doctorScheduleRepositry;
        private readonly IDoctorRepositry _doctorRepositry;
        private readonly IMapper _mapper;

        public ScheduleController(IDoctorScheduleRepositry doctorScheduleRepositry,
            IDoctorRepositry doctorRepositry, IMapper mapper)
        {
            _doctorScheduleRepositry = doctorScheduleRepositry;
            _doctorRepositry = doctorRepositry;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllDoctorSchedules()
        {
            if (User.IsInRole("Admin"))
            {
                var doctorSchedule = _mapper.Map<List<ScheduleDto>>(await _doctorScheduleRepositry.GetDoctorSchedules());
                return Ok(doctorSchedule);
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctorScheduleUser = await _doctorScheduleRepositry.GetDoctorScheduleByUserId(userId);
            if (doctorScheduleUser == null)
                return NotFound();
            return Ok(_mapper.Map<ScheduleDto>(doctorScheduleUser));
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("{scheduleId:int}")]
        public async Task<IActionResult> GetDoctotScheduleById(int scheduleId)
        {
            if (!await _doctorScheduleRepositry.DoctorScheduleExists(scheduleId))
                return NotFound();
            var doctorSchedule = _mapper.Map<ScheduleDto>(await _doctorScheduleRepositry.GetDoctorSchedule(scheduleId));
            return Ok(doctorSchedule);
        }
        [HttpPost]
        public async Task<IActionResult> CreateDoctorSchedule([FromBody]CreateScheduleDto createScheduleDto)
        {
            if (createScheduleDto is null)
                return BadRequest();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!await _doctorRepositry.DoctorExists(createScheduleDto.DoctorId))
            {
                ModelState.AddModelError("", "Doctor not found");
                return NotFound(ModelState);

            }
            var DoctorScheduleMap = _mapper.Map<DoctorSchedule>(createScheduleDto);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.IsInRole("Doctor"))
            {
                if (userId != DoctorScheduleMap.Doctor.UserId)
                    return Forbid();
            }
            if (!User.IsInRole("Admin"))
            DoctorScheduleMap.UserId=userId;
            if (DoctorScheduleMap.EndTime <= DoctorScheduleMap.StartTime)
            {
                ModelState.AddModelError("", "EndTime must be greater than StartTime");
                return BadRequest(ModelState);
            }
            var hasConflict = await _doctorScheduleRepositry.HasScheduleConflict(DoctorScheduleMap.DoctorId,
        DoctorScheduleMap.DayOfWeek,DoctorScheduleMap.StartTime,DoctorScheduleMap.EndTime);
            if (hasConflict)
            {
                ModelState.AddModelError("", "Schedule conflicts with existing one");
                return Conflict(ModelState); 
            }
            if (!await _doctorScheduleRepositry.CreateDoctorSchedule(DoctorScheduleMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok("Successfully created");

        }
        [HttpPut("{scheduleId:int}")]
        public async Task<IActionResult> UpdateDoctorSchedule(int scheduleId,
            [FromBody] UpdateScheduleDto updateScheduleDto)
        {
            if (updateScheduleDto is null)
                return BadRequest(ModelState);
            if (!await _doctorScheduleRepositry.DoctorScheduleExists(scheduleId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var DoctorScheduleMap = await _doctorScheduleRepositry.GetDoctorSchedule(scheduleId);
            if (User.IsInRole("Doctor"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != DoctorScheduleMap.UserId)
                    return Forbid();
            }
            _mapper.Map(updateScheduleDto, DoctorScheduleMap);
            if (DoctorScheduleMap.EndTime <= DoctorScheduleMap.StartTime)
            {
                ModelState.AddModelError("", "EndTime must be greater than StartTime");
                return BadRequest(ModelState);
            }
            var hasConflict = await _doctorScheduleRepositry.HasScheduleConflict(DoctorScheduleMap.DoctorId,
             DoctorScheduleMap.DayOfWeek, DoctorScheduleMap.StartTime, DoctorScheduleMap.EndTime, scheduleId);
            if (hasConflict)
            {
                ModelState.AddModelError("", "Schedule conflicts with existing one");
                return Conflict(ModelState);
            }
            if (!await _doctorScheduleRepositry.UpdateDoctorSchedule(DoctorScheduleMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
        [HttpDelete("{scheduleId:int}")]
        public async Task<IActionResult> DeletescheduleDoctor(int scheduleId)
        {
            if (!await _doctorScheduleRepositry.DoctorScheduleExists(scheduleId))
                return NotFound();
            var DelDoctorschedule = await _doctorScheduleRepositry.GetDoctorSchedule(scheduleId);
            if (User.IsInRole("Doctor"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != DelDoctorschedule.UserId)
                    return Forbid();
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _doctorScheduleRepositry.DeleteDoctorSchedule(DelDoctorschedule))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();

        }
    }
}
