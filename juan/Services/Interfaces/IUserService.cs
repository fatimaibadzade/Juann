using Microsoft.AspNetCore.Identity;

namespace juan.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<(IdentityUser User, IList<string> Roles)>> GetAllUsersWithRolesAsync();
        Task ToggleAdminRoleAsync(string userId);
    }
}