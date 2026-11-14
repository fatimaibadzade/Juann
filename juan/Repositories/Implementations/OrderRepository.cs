using juan.Data;
using juan.Models;
using juan.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace juan.Repositories.Implementations
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context) => _context = context;

        public async Task<List<Order>> GetAllAsync() =>
            await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

        public async Task<Order?> GetByIdAsync(int id) =>
            await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

        public async Task AddAsync(Order order) => await _context.Orders.AddAsync(order);

        public void Update(Order order) => _context.Orders.Update(order);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}