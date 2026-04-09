using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Patients.DTo.Account;
using Patients.Models;
using System.Data;
using System.Security.Claims;

namespace Patients.Controllers
{
    [Authorize(Roles ="Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public AdminController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }
        [HttpGet("Users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = _userManager.Users.ToList();
            var result = new List<AdminUserDto>();
            foreach (var user in users)
            {
                var roles=await _userManager.GetRolesAsync(user);
                result.Add(new AdminUserDto
                {
                    Id=user.Id,
                    UserName=user.UserName,
                    Email=user.Email,
                    Roles=roles
                });
            }
            return Ok(result);
        }
        [HttpPost("change-role")]
        public async Task<IActionResult> ChangeUserRoleDto(ChangeUserRoleDto dto)
        {
            var user= await _userManager.FindByIdAsync(dto.UserId);
            if (user == null)
                return NotFound("User not found");

            var currentRoles = await _userManager.GetRolesAsync(user);

            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (dto.Role != "Doctor" && dto.Role != "User" && dto.Role!="Admin")
                return BadRequest("Role is not found");
            var result = await _userManager.AddToRoleAsync(user,dto.Role);
            if (!result.Succeeded)
                return BadRequest(result.Errors);
            return Ok("Role updated successfully");


        }
        [HttpDelete("user/{userId}")]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return NotFound("User Not Found");
            var currentAdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == currentAdminId)
                return BadRequest("You cannot delete yourself");
            
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);
            return Ok("Role deleted successfully");
        }
    }
}
