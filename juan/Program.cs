using juan.Data;
using juan.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using juan.Services;
using juan.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".Juan.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddSingleton<AccountLinkBuilder>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IEmailRequestRateLimiter, EmailRequestRateLimiter>();
builder.Services.AddSingleton<AccountEmailQueue>();
builder.Services.AddSingleton<IAccountEmailQueue>(sp => sp.GetRequiredService<AccountEmailQueue>());
builder.Services.AddHostedService<AccountEmailSender>();

// Подключение базы данных
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Подключение Identity (пользователи и роли)
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

builder.Services.AddAuthentication()
    .AddCookie(AdminAuthenticationDefaults.Scheme, options =>
    {
        options.Cookie.Name = ".Juan.Admin";
        options.LoginPath = "/Admin/Account/Login";
        options.AccessDeniedPath = "/Admin/Account/Login";
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Инициализация данных (Seed Data + Variants + Admin + Member)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);

    var dbContext = services.GetRequiredService<AppDbContext>();
    if (!await dbContext.Variants.AnyAsync())
    {
        var products = await dbContext.Products.ToListAsync();
        var colors = new[] { "Black", "White", "Pink", "Grey", "Purple", "Blue" };
        var sizes = new[] { "38", "39", "40", "41", "42" };

        var variants = new List<Variant>();
        for (int i = 0; i < products.Count; i++)
        {
            var primaryColor = colors[i % colors.Length];
            var secondaryColor = colors[(i + 1) % colors.Length];

            variants.Add(new Variant { ProductId = products[i].Id, Color = primaryColor, Size = sizes[i % sizes.Length], Stock = 10 });
            variants.Add(new Variant { ProductId = products[i].Id, Color = primaryColor, Size = sizes[(i + 1) % sizes.Length], Stock = 8 });
            variants.Add(new Variant { ProductId = products[i].Id, Color = secondaryColor, Size = sizes[(i + 2) % sizes.Length], Stock = 5 });
        }

        if (variants.Count > 0)
        {
            dbContext.Variants.AddRange(variants);
            await dbContext.SaveChangesAsync();
        }
    }

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    if (!await roleManager.RoleExistsAsync("Member"))
    {
        await roleManager.CreateAsync(new IdentityRole("Member"));
    }

    var adminEmail = "admin@juan.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(adminUser, "Admin123!");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}

app.Run();