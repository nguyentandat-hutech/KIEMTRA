using CourseRegistrationApplication.Data;
using CourseRegistrationApplication.Models;
using CourseRegistrationApplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Database ──────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Identity ──────────────────────────────────────────────────────────────────
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit           = true;
    options.Password.RequiredLength         = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase       = false;
    options.Password.RequireLowercase       = true;

    options.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers      = true;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ── Google External Login ─────────────────────────────────────────────────────
// Đọc ClientId và ClientSecret từ appsettings.json (section Authentication:Google)
// Để lấy credentials: https://console.cloud.google.com/apis/credentials
var googleClientId     = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

if (!string.IsNullOrWhiteSpace(googleClientId) &&
    !string.IsNullOrWhiteSpace(googleClientSecret) &&
    googleClientId != "YOUR_GOOGLE_CLIENT_ID")
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            // Đọc từ appsettings.json hoặc User Secrets (môi trường production)
            options.ClientId     = googleClientId;
            options.ClientSecret = googleClientSecret;

            // URL callback sau khi Google xác thực xong
            // (phải đăng ký đúng URL này trong Google Cloud Console)
            options.CallbackPath = "/signin-google";

            // Scope mặc định: openid, profile, email
            // Có thể thêm nếu cần: options.Scope.Add("...");
        });
}

// ── Cấu hình Cookie Authentication paths ─────────────────────────────────────
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath       = "/Account/Login";       // redirect khi chưa đăng nhập
    options.LogoutPath      = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied"; // redirect khi không đủ quyền
    options.SlidingExpiration = true;
    options.ExpireTimeSpan  = TimeSpan.FromHours(8);
});

// ── Authorization Policies ────────────────────────────────────────────────────
// Yêu cầu:
//   /courses  → Cho phép tất cả mọi người truy cập
//   /enroll/  → Chỉ cho phép tài khoản Role "STUDENT"
//   /admin/*  → Chỉ cho phép tài khoản Role "ADMIN"
builder.Services.AddAuthorization(options =>
{
    // Policy cho STUDENT — dùng tại EnrollController
    options.AddPolicy("StudentOnly", policy =>
        policy.RequireRole("STUDENT"));

    // Policy cho ADMIN — dùng tại Area Admin
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("ADMIN"));
});

// ── Application Services ──────────────────────────────────────────────────────
builder.Services.AddScoped<IFileUploadService, FileUploadService>();

// ── MVC + Areas ───────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ── Middleware ────────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();  // phải trước UseAuthorization
app.UseAuthorization();

// ── Routes ────────────────────────────────────────────────────────────────────

// ✅ Yêu cầu 3a: /courses → Cho phép tất cả mọi người truy cập (AllowAnonymous)
app.MapControllerRoute(
    name:    "courses",
    pattern: "courses/{action=Index}/{id?}",
    defaults: new { controller = "Courses" })
   .AllowAnonymous();

// ✅ Yêu cầu 3b: /enroll/ → Chỉ cho phép tài khoản Role "STUDENT"
app.MapControllerRoute(
    name:    "enroll",
    pattern: "enroll/{action=Index}/{id?}",
    defaults: new { controller = "Enroll" })
   .RequireAuthorization("StudentOnly");

// Route cho Area Admin — tất cả /admin/* chỉ ADMIN mới vào được
app.MapControllerRoute(
    name:    "areas",
    pattern: "{area:exists}/{controller=Course}/{action=Index}/{id?}")
   .RequireAuthorization("AdminOnly");

// Route mặc định (trang chủ công khai)
app.MapControllerRoute(
    name:    "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ── Seed tài khoản Admin mặc định khi khởi động ───────────────────────────────
await SeedAdminAsync(app);

app.Run();

// ════════════════════════════════════════════════════════════════════════════════
// Hàm tự động tạo tài khoản ADMIN nếu chưa tồn tại
// Email   : admin@coursereg.com
// Password: Admin@123
// ════════════════════════════════════════════════════════════════════════════════
static async Task SeedAdminAsync(WebApplication app)
{
    using var scope       = app.Services.CreateScope();
    var userManager       = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager       = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // 1. Đảm bảo role ADMIN tồn tại
    if (!await roleManager.RoleExistsAsync("ADMIN"))
        await roleManager.CreateAsync(new IdentityRole("ADMIN"));

    // 2. Đảm bảo role STUDENT tồn tại
    if (!await roleManager.RoleExistsAsync("STUDENT"))
        await roleManager.CreateAsync(new IdentityRole("STUDENT"));

    // 3. Tạo tài khoản Admin nếu chưa có
    const string adminEmail    = "admin@coursereg.com";
    const string adminPassword = "Admin@123";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email    = adminEmail,
            FullName = "Quản trị viên",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(adminUser, "ADMIN");
    }
}
