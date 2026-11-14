using juan.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace juan.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<IdentityUser> _userManager;
        public UserService(UserManager<IdentityUser> userManager) => _userManager = userManager;

        public async Task<List<(IdentityUser User, IList<string> Roles)>> GetAllUsersWithRolesAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var result = new List<(IdentityUser, IList<string>)>();
            foreach (var user in users)
            {
                result.Add((user, await _userManager.GetRolesAsync(user)));
            }
            return result;
        }

        public async Task ToggleAdminRoleAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return;

            if (await _userManager.IsInRoleAsync(user, "Admin"))
                await _userManager.RemoveFromRoleAsync(user, "Admin");
            else
                await _userManager.AddToRoleAsync(user, "Admin");
        }
    }
}