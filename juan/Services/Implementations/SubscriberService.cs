using juan.Data;
using juan.Models;
using juan.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace juan.Services.Implementations
{
    public class SubscriberService : ISubscriberService
    {
        private readonly AppDbContext _context;

        public SubscriberService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> SubscribeAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                return "Enter a valid email address.";

            email = email.Trim().ToLowerInvariant();
            var existing = await _context.Subscribers.FirstOrDefaultAsync(s => s.Email == email);
            if (existing != null)
            {
                if (!existing.IsActive)
                {
                    existing.IsActive = true;
                    await _context.SaveChangesAsync();
                    return "You are subscribed again.";
                }

                return "This email is already subscribed.";
            }

            await _context.Subscribers.AddAsync(new Subscriber
            {
                Email = email,
                IsActive = true,
                SubscribedDate = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return "You are subscribed. New products will be emailed to you.";
        }

        public async Task<List<Subscriber>> GetAllAsync()
        {
            return await _context.Subscribers
                .OrderByDescending(s => s.SubscribedDate)
                .ToListAsync();
        }

        public Task<int> CountAsync() => _context.Subscribers.CountAsync(s => s.IsActive);
    }
}
