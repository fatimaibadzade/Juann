using juan.Models;

namespace juan.Services.Interfaces
{
    public interface ISubscriberService
    {
        Task<string> SubscribeAsync(string email);
        Task<List<Subscriber>> GetAllAsync();
        Task<int> CountAsync();
    }
}
