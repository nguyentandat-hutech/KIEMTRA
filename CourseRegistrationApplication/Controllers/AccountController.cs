using System.Security.Claims;
using CourseRegistrationApplication.Models;
using CourseRegistrationApplication.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CourseRegistrationApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser>   _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole>      _roleManager;

        public AccountController(
            UserManager<ApplicationUser>   userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole>      roleManager)
        {
            _userManager   = userManager;
            _signInManager = signInManager;
            _roleManager   = roleManager;
        }

        // ════════════════════════════════════════════════════════════
        // GET  /Account/Login
        // ════════════════════════════════════════════════════════════
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            // Nếu đã đăng nhập thì về /home
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToHome();

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        // ════════════════════════════════════════════════════════════
        // POST /Account/Login
        // Yêu cầu: Sau khi đăng nhập thành công → chuyển hướng về /home
        // ════════════════════════════════════════════════════════════
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(vm);

            // Dùng Identity SignInManager để đăng nhập
            var result = await _signInManager.PasswordSignInAsync(
                userName:          vm.Email,
                password:          vm.Password,
                isPersistent:      vm.RememberMe,
                lockoutOnFailure:  true);

            if (result.Succeeded)
            {
                // Lấy user để kiểm tra role
                var user = await _userManager.FindByEmailAsync(vm.Email)
                        ?? await _userManager.FindByNameAsync(vm.Email);

                // ✅ ADMIN → vào thẳng trang quản trị
                if (user != null && await _userManager.IsInRoleAsync(user, "ADMIN"))
                    return RedirectToAction("Index", "Course", new { area = "Admin" });

                // Có returnUrl hợp lệ thì ưu tiên returnUrl
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                // STUDENT / người dùng thường → về trang chủ
                return RedirectToHome();
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Tài khoản đã bị khóa tạm thời. Vui lòng thử lại sau 5 phút.");
                return View(vm);
            }

            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(vm);
        }

        // ════════════════════════════════════════════════════════════
        // GET  /Account/Register
        // ════════════════════════════════════════════════════════════
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToHome();

            return View(new RegisterViewModel());
        }

        // ════════════════════════════════════════════════════════════
        // POST /Account/Register
        // Yêu cầu:
        //   - Form gồm Username, Email, Password
        //   - Lưu vào bảng AspNetUsers
        //   - Tự động gán Role "STUDENT" sau khi đăng ký thành công
        // ════════════════════════════════════════════════════════════
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            // Tạo ApplicationUser — lưu vào bảng AspNetUsers
            var user = new ApplicationUser
            {
                UserName = vm.UserName,   // ← Username từ form
                Email    = vm.Email,       // ← Email từ form
                FullName = vm.UserName,    // dùng username làm FullName mặc định
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, vm.Password);

            if (result.Succeeded)
            {
                // ✅ Yêu cầu: tự động gán Role "STUDENT" cho tài khoản mới
                if (!await _roleManager.RoleExistsAsync("STUDENT"))
                    await _roleManager.CreateAsync(new IdentityRole("STUDENT"));

                await _userManager.AddToRoleAsync(user, "STUDENT");

                // Tự động đăng nhập sau khi đăng ký
                await _signInManager.SignInAsync(user, isPersistent: false);

                TempData["Success"] = $"Đăng ký thành công! Chào mừng {user.UserName} 🎉";
                return RedirectToHome();
            }

            // Hiển thị lỗi từ Identity (trùng username, email, password yếu...)
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(vm);
        }

        // ════════════════════════════════════════════════════════════
        // POST /Account/Logout
        // ════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToHome();
        }

        // ════════════════════════════════════════════════════════════
        // POST /Account/ExternalLogin
        // Khởi động luồng đăng nhập bằng Google
        // ════════════════════════════════════════════════════════════
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            // Tạo redirect URL về ExternalLoginCallback sau khi Google xác thực xong
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account",
                new { returnUrl });

            var properties = _signInManager
                .ConfigureExternalAuthenticationProperties(provider, redirectUrl);

            // Chuyển hướng sang trang đăng nhập của Google
            return Challenge(properties, provider);
        }

        // ════════════════════════════════════════════════════════════
        // GET  /Account/ExternalLoginCallback
        // Google gọi callback này sau khi xác thực thành công
        // ════════════════════════════════════════════════════════════
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            // Nếu Google trả về lỗi
            if (remoteError != null)
            {
                TempData["Error"] = $"Đăng nhập Google thất bại: {remoteError}";
                return RedirectToAction(nameof(Login));
            }

            // Lấy thông tin từ Google
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                TempData["Error"] = "Không lấy được thông tin từ Google.";
                return RedirectToAction(nameof(Login));
            }

            // Thử đăng nhập nếu tài khoản đã liên kết với Google trước đó
            var signInResult = await _signInManager.ExternalLoginSignInAsync(
                info.LoginProvider, info.ProviderKey,
                isPersistent: false, bypassTwoFactor: true);

            if (signInResult.Succeeded)
                return RedirectToHome();

            // Tài khoản chưa tồn tại → tự động tạo mới
            var email    = info.Principal.FindFirstValue(ClaimTypes.Email)!;
            var fullName = info.Principal.FindFirstValue(ClaimTypes.Name) ?? email;
            var picture  = info.Principal.FindFirstValue("picture"); // avatar URL từ Google

            // Kiểm tra email đã đăng ký chưa
            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser == null)
            {
                // Tạo user mới từ thông tin Google
                existingUser = new ApplicationUser
                {
                    UserName       = email,
                    Email          = email,
                    FullName       = fullName,
                    EmailConfirmed = true   // Google đã xác minh email rồi
                };

                var createResult = await _userManager.CreateAsync(existingUser);
                if (!createResult.Succeeded)
                {
                    TempData["Error"] = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Login));
                }

                // Gán role STUDENT mặc định
                if (!await _roleManager.RoleExistsAsync("STUDENT"))
                    await _roleManager.CreateAsync(new IdentityRole("STUDENT"));

                await _userManager.AddToRoleAsync(existingUser, "STUDENT");
            }

            // Liên kết tài khoản với Google provider
            await _userManager.AddLoginAsync(existingUser, info);

            // Đăng nhập
            await _signInManager.SignInAsync(existingUser, isPersistent: false);
            TempData["Success"] = $"Đăng nhập bằng Google thành công! Chào mừng {existingUser.FullName} 🎉";
            return RedirectToHome();
        }

        // ════════════════════════════════════════════════════════════
        // GET  /Account/AccessDenied
        // ════════════════════════════════════════════════════════════
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // ── Helper: redirect về /home ────────────────────────────────
        private IActionResult RedirectToHome()
            => RedirectToAction("Index", "Home");
    }
}
