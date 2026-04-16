using ERP_Management_Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static ERP_Management_DAL.Common;

namespace ERP_Management_Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IBaseApiService _apiService;

        public AccountController(IBaseApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Nếu đã đăng nhập rồi thì về Dashboard
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Dashboard");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid) return View(model);

            // Truyền rõ ràng: Gửi đi LoginRequest, Nhận về LoginResponse
            var result = await _apiService.PostAsync<LoginRequest, LoginResponse>("api/auth/login", model);

            if (result != null && !string.IsNullOrEmpty(result.Token))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, model.Username),
                    new Claim(ClaimTypes.Role, result.Role ?? "Director"),
                    new Claim("FullName", result.FullName ?? ""),
                    new Claim("Token", result.Token)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                // Lưu Token vào Session để các API sau sử dụng
                HttpContext.Session.SetString("JWToken", result.Token);

                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
