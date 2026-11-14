using juan.Models;
using juan.Repositories.Interfaces;
using juan.Services.Interfaces;
using juan.ViewModels.Product;

namespace juan.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ISubscriberService _subscriberService;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _env;

        public ProductService(
            IProductRepository productRepo,
            ICategoryRepository categoryRepo,
            ISubscriberService subscriberService,
            IEmailService emailService,
            IWebHostEnvironment env)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _subscriberService = subscriberService;
            _emailService = emailService;
            _env = env;
        }

        public async Task<ProductIndexVM> GetCatalogAsync(string? search, int? categoryId, int page, int pageSize = 6)
        {
            var (items, totalCount) = await _productRepo.GetPagedAsync(search, categoryId, page, pageSize);
            return new ProductIndexVM
            {
                Products = items,
                Categories = await _categoryRepo.GetAllAsync(),
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                CategoryId = categoryId,
                Search = search
            };
        }

        public async Task<ProductDetailVM?> GetDetailAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return null;

            return new ProductDetailVM
            {
                Product = product,
                RelatedProducts = await _productRepo.GetRelatedAsync(product.CategoryId, product.Id)
            };
        }

        public async Task<List<Product>> GetAllAsync() => await _productRepo.GetAllAsync();
        public async Task<Product?> GetOneAsync(int id) => await _productRepo.GetByIdAsync(id);

        public async Task CreateAsync(Product product, IFormFile? imageFile, string baseUrl)
        {
            if (imageFile != null)
                product.ImageUrl = await SaveImageAsync(imageFile);

            await _productRepo.AddAsync(product);
            await _productRepo.SaveChangesAsync();

            // Пункт 9: Отправка email всем подписчикам со ссылкой на Detail нового товара
            var subscribers = await _subscriberService.GetAllAsync();
            string productLink = $"{baseUrl}/Product/Detail/{product.Id}";
            string body = $"<h3>New Product Added: {product.Name}</h3><p>Price: ${product.Price}</p><a href='{productLink}'>View Product Details</a>";

            foreach (var sub in subscribers)
            {
                await _emailService.SendEmailAsync(sub.Email, "New Arrival in Juan Store!", body);
            }
        }

        public async Task UpdateAsync(Product product, IFormFile? imageFile)
        {
            var existing = await _productRepo.GetByIdAsync(product.Id);
            if (existing == null) return;

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.StockCount = product.StockCount;
            existing.CategoryId = product.CategoryId;

            if (imageFile != null)
                existing.ImageUrl = await SaveImageAsync(imageFile);

            _productRepo.Update(existing);
            await _productRepo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product != null)
            {
                product.IsDeleted = true;
                _productRepo.Update(product);
                await _productRepo.SaveChangesAsync();
            }
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            string fileName = $"{Guid.NewGuid()}_{file.FileName}";
            string folder = Path.Combine(_env.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
            return fileName;
        }
    }
}