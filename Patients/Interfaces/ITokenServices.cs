using Microsoft.AspNetCore.Identity;
using Patients.Models;

namespace Patients.Interfaces
{
    public interface ITokenServices
    {
        Task<string> CreateToken(AppUser user, UserManager<AppUser> userManager);
    }
}
