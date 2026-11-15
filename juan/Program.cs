var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Настройка обработки ошибок для Production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Подключение статических файлов (CSS, JS, картинки из wwwroot)
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Настройка маршрутизации по умолчанию
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);


app.Run();