using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Business.Concrete;
using TarimETicaret.Data;
using TarimETicaret.Data.Abstract;
using TarimETicaret.Data.Concrete;
using TarimETicaret.Entity;
using TarimETicaret.Web;
using TarimETicaret.Web.SeedData;

var builder = WebApplication.CreateBuilder(args);

//Veritabanı Bağlantısı
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Identity Ayarları
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.User.RequireUniqueEmail = true;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders()
.AddErrorDescriber<TurkceIdentityErrorDescriber>();
//En son satır web sayfasında çıkan İngilizce hataların, örneğin şifre oluştururken gerekli kurallara uyulmadığında çıkan İngilizce hataların Türkçe göserilmesi için yazılmıştır.

//Cookie Ayarları
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

//Generic Repository
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

//Servisler
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//Seed Data yani başlangıçtaki admin kullanıcının oluşturulması için gereken kod
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedDataInitializer.SeedAsync(services);
}

app.Run();
