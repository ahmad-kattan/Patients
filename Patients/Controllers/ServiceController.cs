using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patients.DTo.DoctorDTo;
using Patients.DTo;
using Patients.DTo.PatientDTO;
using Patients.DTo.ServiceDTO;
using Patients.Interfaces;
using Patients.Models;
using Patients.Repositry;
using System.Numerics;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Patients.Controllers
{
    [Authorize(Roles ="Admin,Doctor")]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceRepositry _serviceRepositry;
        private readonly IMapper _mapper;

        public ServiceController(IServiceRepositry serviceRepositry, IMapper mapper)
        {
            _serviceRepositry = serviceRepositry;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllService([FromQuery] ServiceFilterDto query)
        {
            var service = await _serviceRepositry.GetServices(query);
            var mapped = new PagedResultDto<ServiceDto>
            {
                PageNumber = service.PageNumber,
                PageSize = service.PageSize,
                TotalCount = service.TotalCount,
                TotalPages = service.TotalPages,
                Items = _mapper.Map<List<ServiceDto>>(service.Items)
            };
            return Ok(mapped);
        }
        [HttpGet("{serviceId:int}")]
        public async Task<IActionResult> GetServiceById(int serviceId)
        {
            if (!await _serviceRepositry.ServiceExists(serviceId))
                return NotFound();
            var service = _mapper.Map<ServiceDto>(await _serviceRepositry.GetService(serviceId));
            return Ok(service);
        }
        [HttpPost]
        public async Task<IActionResult> CreateService(CreateServiceDto createServiceDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (createServiceDto is null)
                return BadRequest();
            if (await _serviceRepositry.ServiceNameExistsAsync(createServiceDto.Name))
            {
                ModelState.AddModelError("", "Service already exists");
                return StatusCode(422, ModelState);
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var serviceMap = _mapper.Map<Service>(createServiceDto);
            if(!(User.IsInRole("Admin")))
            serviceMap.UserId = userId;
            if (!await _serviceRepositry.CreateService(serviceMap))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return Ok("Successfully created");

        }
        [HttpPut("{serviceId:int}")]
        public async Task<IActionResult> UpdateService(int serviceId, [FromBody] CreateServiceDto updateService)
        {
            if (updateService is null)
                return BadRequest(ModelState);
            if (!await _serviceRepositry.ServiceExists(serviceId))
                return NotFound();
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
           
            var service = await _serviceRepositry.GetService(serviceId);
            if (User.IsInRole("Doctor"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != service.UserId)
                    return Forbid();
            }
            _mapper.Map(updateService, service);
            if (!await _serviceRepositry.UpdateService(service))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();
        }
        [HttpDelete("{serviceId:int}")]
        public async Task<IActionResult> DeleteService(int serviceId)
        {
            if (!await _serviceRepositry.ServiceExists(serviceId))
                return NotFound();
            var DelService = await _serviceRepositry.GetService(serviceId);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (User.IsInRole("Doctor"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId != DelService.UserId)
                    return Forbid();
            }

            if (!await _serviceRepositry.DeleteService(DelService))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }
            return NoContent();

        }
    }
}
