using Microsoft.AspNetCore.Authentication.Cookies;
using static ERP_Management_DAL.Common;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Đường dẫn trang login
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8); // Thời gian sống của phiên đăng nhập
    });

builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();

// 2. Đăng ký Session (nếu bạn dùng Session để lưu Token)
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
});

// 3. Đăng ký BaseApiService
builder.Services.AddHttpClient<IBaseApiService, BaseApiService>(client =>
{
    client.BaseAddress = new Uri("https://api.yourcompany.com/");
});

var app = builder.Build();

// //2. Kích hoạt Authentication & Authorization
//app.UseSession();
//app.UseAuthentication();
//app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    //pattern: "{controller=Dashboard}/{action=Index}/{id?}"),
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
