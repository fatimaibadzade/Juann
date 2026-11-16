using Microsoft.AspNetCore.Identity;

namespace juan.Areas.Admin.Models
{
    public class UserWithRolesViewModel
    {
        public IdentityUser User { get; set; } = null!;
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
