using ATMotors.Web.Services;
using QuestPDF.Infrastructure;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<CarApiClient>(c =>
{
    c.BaseAddress = new Uri("http://localhost:5002/"); // Web API address
});

builder.Services.AddHttpClient<OrderApiClient>(c =>
{
    c.BaseAddress = new Uri("http://localhost:5002/"); // order
});

builder.Services.AddHttpClient<UserApiClient>(c =>
{
    c.BaseAddress = new Uri("http://localhost:5002/");
});

builder.Services.AddHttpClient<RevenueApiClient>(c =>
{
    c.BaseAddress = new Uri("http://localhost:5002/"); // thong ke 
});


//  Thêm session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
QuestPDF.Settings.License = LicenseType.Community;

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();