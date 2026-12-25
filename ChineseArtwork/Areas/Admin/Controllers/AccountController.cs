using ChineseArtwork.Areas.Admin.ViewModels;
using ChineseArtwork.Models;
using ChineseArtwork.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ChineseArtwork.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly ChineseArtworkContext _context;
        private readonly IPasswordService _passwordService;

        public AccountController(ChineseArtworkContext context, IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // 如果用戶已登入，重定向到後台首頁
            if (User?.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());  // 傳遞一個空模型到視圖
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);  // 模型驗證失敗，返回視圖並顯示錯誤
            }

            // 從數據庫查詢藝術家
            var artist = await _context.Artists
                .FirstOrDefaultAsync(a => a.ArtAccount == model.Account && a.ArtStatus == 1);

            // 驗證密碼
            if (artist == null || !_passwordService.VerifyPassword(artist.ArtPassword, model.Password))
            {
                ModelState.AddModelError(string.Empty, "帳號或密碼錯誤");
                return View(model);
            }

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddDays(1)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                (await SignedInArtist.LoadAsync(_context, artist.ArtId))!,
                authProperties);

            // 登入成功，重定向到指定頁面或默認頁面
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        /// <summary>已登入，但沒有這一頁的權限</summary>
        [HttpGet, Authorize]
        public IActionResult Denied() => View();
    }
}
