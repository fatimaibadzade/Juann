using juan.Data;
using juan.Models;
using juan.Services.Interfaces;
using juan.ViewModels.Product;
using Microsoft.EntityFrameworkCore;

namespace juan.Services.Implementations
{
    public class ProductService : IProductService
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ProductService> _logger;

        public ProductService(
            AppDbContext context,
            IEmailService emailService,
            IWebHostEnvironment environment,
            ILogger<ProductService> logger)
        {
            _context = context;
            _emailService = emailService;
            _environment = environment;
            _logger = logger;
        }

        public async Task<ProductIndexVM> GetPagedAsync(string? search, int? categoryId, int page, int pageSize = 9)
        {
            if (page < 1)
                page = 1;

            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) || p.Description.Contains(term));
            }

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            var totalCount = await query.CountAsync();
            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages > 0 && page > totalPages)
                page = totalPages;

            var products = totalCount == 0
                ? new List<Product>()
                : await query
                    .OrderByDescending(p => p.CreatedDate)
                    .ThenByDescending(p => p.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            return new ProductIndexVM
            {
                Products = products.Select(product => new ProductDetailVM
                {
                    Product = product,
                    RelatedProducts = []
                }).ToList(),
                Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
                CurrentPage = page,
                TotalPages = totalPages,
                TotalCount = totalCount,
                Search = search,
                CategoryId = categoryId
            };
        }

        public async Task<List<Product>> GetLatestAsync(int count)
        {
            return await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedDate)
                .ThenByDescending(p => p.Id)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Product?> GetOneAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public Task<int> CountAsync() => _context.Products.CountAsync();

        public async Task<string?> CreateAsync(ProductFormVM model, string baseUrl)
        {
            var validationError = ValidatePrices(model);
            if (validationError != null)
                return validationError;

            if (model.Image == null)
                return "Image is required.";

            var saved = await SaveImageAsync(model.Image);
            if (saved.Error != null)
                return saved.Error;

            var product = new Product
            {
                Name = model.Name.Trim(),
                Price = model.Price,
                DiscountPrice = NormalizeDiscount(model.DiscountPrice),
                CategoryId = model.CategoryId,
                StockCount = model.StockCount,
                Description = model.Description?.Trim() ?? string.Empty,
                ImageUrl = saved.FileName!,
                CreatedDate = DateTime.UtcNow
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            await NotifySubscribersAsync(product, baseUrl);
            return null;
        }

        public async Task<string?> UpdateAsync(ProductFormVM model)
        {
            var validationError = ValidatePrices(model);
            if (validationError != null)
                return validationError;

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == model.Id);
            if (product == null)
                return "Product was not found.";

            if (model.Image != null)
            {
                var saved = await SaveImageAsync(model.Image);
                if (saved.Error != null)
                    return saved.Error;
                product.ImageUrl = saved.FileName!;
            }

            product.Name = model.Name.Trim();
            product.Price = model.Price;
            product.DiscountPrice = NormalizeDiscount(model.DiscountPrice);
            product.CategoryId = model.CategoryId;
            product.StockCount = model.StockCount;
            product.Description = model.Description?.Trim() ?? string.Empty;
            await _context.SaveChangesAsync();
            return null;
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return (false, "Product was not found.");

            var usedInOrders = await _context.OrderItems.AnyAsync(i => i.ProductId == id);
            if (usedInOrders)
                return (false, "This product is part of an order and cannot be deleted.");

            var basketItems = await _context.BasketItems.Where(i => i.ProductId == id).ToListAsync();
            _context.BasketItems.RemoveRange(basketItems);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return (true, "Product deleted.");
        }

        private async Task NotifySubscribersAsync(Product product, string baseUrl)
        {
            var subscribers = await _context.Subscribers.Where(s => s.IsActive).ToListAsync();
            if (subscribers.Count == 0)
                return;

            var link = $"{baseUrl.TrimEnd('/')}/Product/Detail/{product.Id}";
            var subject = $"New product: {product.Name}";
            var body = $"""
                <h2>A new product is in the Juan store</h2>
                <p><strong>{product.Name}</strong> — ${product.SalePrice:0.00}</p>
                <p><a href="{link}">Open product details</a></p>
                """;

            foreach (var subscriber in subscribers)
            {
                var sent = await _emailService.SendEmailAsync(subscriber.Email, subject, body);
                if (!sent)
                    _logger.LogInformation("New product link for {Email}: {Link}", subscriber.Email, link);
            }
        }

        private static string? ValidatePrices(ProductFormVM model)
        {
            if (model.DiscountPrice.HasValue && model.DiscountPrice.Value > 0 && model.DiscountPrice.Value >= model.Price)
                return "Discount price must be lower than the price.";
            return null;
        }

        private static decimal? NormalizeDiscount(decimal? discountPrice)
        {
            if (!discountPrice.HasValue || discountPrice.Value <= 0)
                return null;
            return discountPrice;
        }

        private async Task<(string? FileName, string? Error)> SaveImageAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return (null, "Only jpg, png, and webp images are allowed.");

            if (file.Length > 2 * 1024 * 1024)
                return (null, "Image must be 2 MB or smaller.");

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var folder = Path.Combine(_environment.WebRootPath, "img", "product");
            Directory.CreateDirectory(folder);

            var path = Path.Combine(folder, fileName);
            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return (fileName, null);
        }

    }
}
