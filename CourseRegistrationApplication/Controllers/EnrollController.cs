using CourseRegistrationApplication.Data;
using CourseRegistrationApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApplication.Controllers
{
    /// <summary>
    /// Route /enroll/ — Chỉ cho phép tài khoản có Role "STUDENT" truy cập.
    /// </summary>
    [Route("enroll")]
    [Authorize(Roles = "STUDENT")]
    public class EnrollController : Controller
    {
        private readonly ApplicationDbContext         _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EnrollController(
            ApplicationDbContext         context,
            UserManager<ApplicationUser> userManager)
        {
            _context     = context;
            _userManager = userManager;
        }

        // ════════════════════════════════════════════════════════════
        // GET /enroll — Danh sách học phần sinh viên đã đăng ký
        // ════════════════════════════════════════════════════════════
        [HttpGet("")]
        [HttpGet("index")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                    .ThenInclude(c => c!.Category)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.EnrollDate)
                .AsNoTracking()
                .ToListAsync();

            return View(enrollments);
        }

        // ════════════════════════════════════════════════════════════
        // POST /enroll/toggle/{courseId}
        // AJAX endpoint: đăng ký hoặc hủy đăng ký học phần
        // Trả về JSON: { enrolled: bool, message: string, count: int }
        // ════════════════════════════════════════════════════════════
        [HttpPost("toggle/{courseId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int courseId)
        {
            var userId = _userManager.GetUserId(User);

            // Kiểm tra học phần tồn tại
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                return Json(new { success = false, message = "Học phần không tồn tại." });

            // Tìm bản ghi Enrollment hiện tại
            var existing = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            bool nowEnrolled;
            string message;

            if (existing != null)
            {
                // ── Đã đăng ký → HỦY đăng ký ──────────────────────────
                _context.Enrollments.Remove(existing);
                await _context.SaveChangesAsync();
                nowEnrolled = false;
                message     = $"Đã hủy đăng ký học phần \"{course.Name}\".";
            }
            else
            {
                // ── Chưa đăng ký → ĐĂNG KÝ ────────────────────────────
                _context.Enrollments.Add(new Enrollment
                {
                    UserId     = userId!,
                    CourseId   = courseId,
                    EnrollDate = DateTime.Now
                });
                await _context.SaveChangesAsync();
                nowEnrolled = true;
                message     = $"Đăng ký học phần \"{course.Name}\" thành công!";
            }

            // Trả về số học phần đã đăng ký hiện tại (dùng cập nhật badge)
            int totalEnrolled = await _context.Enrollments
                .CountAsync(e => e.UserId == userId);

            return Json(new
            {
                success  = true,
                enrolled = nowEnrolled,
                message,
                totalEnrolled
            });
        }

        // ════════════════════════════════════════════════════════════
        // POST /enroll/cancel/{enrollmentId}
        // Hủy đăng ký từ trang "Học phần của tôi" (không dùng AJAX)
        // ════════════════════════════════════════════════════════════
        [HttpPost("cancel/{enrollmentId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int enrollmentId)
        {
            var userId = _userManager.GetUserId(User);

            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == enrollmentId && e.UserId == userId);

            if (enrollment == null)
            {
                TempData["Error"] = "Không tìm thấy đăng ký này.";
                return RedirectToAction(nameof(Index));
            }

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã hủy đăng ký học phần \"{enrollment.Course?.Name}\".";
            return RedirectToAction(nameof(Index));
        }
    }
}
