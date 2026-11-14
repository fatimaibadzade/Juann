using juan.Data;
using juan.Models;
using juan.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace juan.Services.Implementations
{
    public class SubscriberService : ISubscriberService
    {
        private readonly AppDbContext _context;
        public SubscriberService(AppDbContext context) => _context = context;

        public async Task<List<Subscriber>> GetAllAsync() =>
            await _context.Subscribers.Where(s => s.IsActive && !s.IsDeleted).ToListAsync();

        public async Task<bool> SubscribeAsync(string email)
        {
            if (await _context.Subscribers.AnyAsync(s => s.Email == email && s.IsActive))
                return false;

            await _context.Subscribers.AddAsync(new Subscriber { Email = email, IsActive = true });
            await _context.SaveChangesAsync();
            return true;
        }
    }
}