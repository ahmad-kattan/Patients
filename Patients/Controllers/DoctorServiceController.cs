using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo.DoctorServiceDTO;
using Patients.DTo.ServiceDTO;
using Patients.Interfaces;
using Patients.Models;
using Patients.Repositry;
using System.Security.Claims;

namespace Patients.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorServiceController : ControllerBase
    {
        private readonly IDoctorServiceRepository _doctorServiceRepo;
        private readonly IServiceRepositry _serviceRepo;
        private readonly IDoctorRepositry _doctorRepo;
        private readonly IMapper _mapper;

        public DoctorServiceController(IDoctorServiceRepository doctorServiceRepository, IServiceRepositry serviceRepositry
            , IDoctorRepositry doctorRepositry, IMapper mapper)
        {
            _doctorServiceRepo = doctorServiceRepository;
            _serviceRepo = serviceRepositry;
            _doctorRepo = doctorRepositry;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDoctoreServices()
        {
            var service = _mapper.Map<List<DoctorServiceDto>>(await _doctorServiceRepo.GetDoctorServices());
            return Ok(service);
        }
        [HttpGet("{doctorserviceId:int}")]
        public async Task<IActionResult> GetDoctoreServiceById(int doctorserviceId)
        {
            if (!await _doctorServiceRepo.DoctorServiceExists(doctorserviceId))
                return NotFound();
            var doctorservice = _mapper.Map<DoctorServiceDto>(await _doctorServiceRepo.GetDoctorServiceByID(doctorserviceId));
            return Ok(doctorservice);
        }
        [HttpGet("doctor/{doctorId:int}services")]
        public async Task<IActionResult> GetServicesByDoctor(int doctorId)
        {

            if (!await _doctorRepo.DoctorExists(doctorId))
                return NotFound("Doctor not found");
            var doctorServices = await _doctorServiceRepo.GetServicesByDoctor(doctorId);
            var result = _mapper.Map<List<DoctorServiceDto>>(doctorServices);
            return Ok(result);
        }
        [HttpGet("service/{serviceId:int}/doctors")]
        public async Task<IActionResult> GetDoctorsByService(int serviceId)
        {

            if (!await _serviceRepo.ServiceExists(serviceId))
                return NotFound("Service not found");
            var doctorServices = await _doctorServiceRepo.GetDoctorsByService(serviceId);
            var result = _mapper.Map<List<DoctorServiceDto>>(doctorServices);
            return Ok(result);
        }
        [Authorize(Roles ="Admin,Doctor")]
        [HttpPost]
        public async Task<IActionResult> CreateDoctoreService(CreateDoctorServiceDto createDoctorServiceDto)
        {
            if (createDoctorServiceDto is null)
                return BadRequest();
            if (!await _doctorRepo.DoctorExists(createDoctorServiceDto.DoctorId))
                return NotFound("Doctor not Found");
            if (!await _serviceRepo.ServiceExists(createDoctorServiceDto.ServiceId))
                return NotFound("Service not Found");
            if (await _doctorServiceRepo.DoctorServiceExists(createDoctorServiceDto.DoctorId,
                createDoctorServiceDto.ServiceId))
                return Conflict("Service already assigned to this doctor");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var doctorService = _mapper.Map<DoctorService>(createDoctorServiceDto);
            if (!User.IsInRole("Admin"))
            doctorService.UserId = userId;
            if (!await _doctorServiceRepo.CreateDoctorService(doctorService))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok("Successfully created");

        }
        [Authorize(Roles = "Admin,Doctor")]
        [HttpDelete("{doctorserviceId:int}")]
        public async Task<IActionResult> Deletedoctorservice(int doctorserviceId)
        {
            if (!await _doctorServiceRepo.DoctorServiceExists(doctorserviceId))
                return NotFound();
            var DelService = await _doctorServiceRepo.GetDoctorServiceByID(doctorserviceId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (User.IsInRole("Doctor"))
            {
                var userId=User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != DelService.UserId)
                    return Forbid();
            }

            if (!await _doctorServiceRepo.DeleteDoctorService(DelService))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();

        }

    }
}
