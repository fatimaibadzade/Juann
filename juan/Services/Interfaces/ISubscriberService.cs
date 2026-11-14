using juan.Models;

namespace juan.Services.Interfaces
{
    public interface ISubscriberService
    {
        Task<List<Subscriber>> GetAllAsync();
        Task<bool> SubscribeAsync(string email);
    }
}