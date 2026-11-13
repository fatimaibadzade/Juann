using juan.ViewModels.Admin;

namespace juan.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserRowVM>> GetAllAsync();
        Task<int> CountAsync();
    }
}
