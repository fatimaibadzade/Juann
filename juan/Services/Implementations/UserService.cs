using juan.Models;
using juan.Services.Interfaces;
using juan.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace juan.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;

        public UserService(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<UserRowVM>> GetAllAsync()
        {
            var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
            var rows = new List<UserRowVM>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                rows.Add(new UserRowVM
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    Roles = string.Join(", ", roles),
                    EmailConfirmed = user.EmailConfirmed
                });
            }

            return rows;
        }

        public Task<int> CountAsync() => _userManager.Users.CountAsync();
    }
}
