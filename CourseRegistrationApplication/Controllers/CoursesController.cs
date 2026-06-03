using CourseRegistrationApplication.Data;
using CourseRegistrationApplication.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApplication.Controllers
{
    /// <summary>
    /// Route /courses — Cho phép tất cả mọi người truy cập (AllowAnonymous).
    /// </summary>
    [Route("courses")]
    [AllowAnonymous]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Models.ApplicationUser> _userManager;
        private const int PageSize = 8;

        public CoursesController(
            ApplicationDbContext context,
            UserManager<Models.ApplicationUser> userManager)
        {
            _context     = context;
            _userManager = userManager;
        }

        // GET /courses  hoặc  /courses?page=N&search=...&categoryId=N
        [HttpGet("")]
        [HttpGet("index")]
        public async Task<IActionResult> Index(int page = 1, string? search = null, int? categoryId = null)
        {
            var query = _context.Courses
                .Include(c => c.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c =>
                    c.Name.Contains(search) || c.Lecturer.Contains(search));

            if (categoryId.HasValue)
                query = query.Where(c => c.CategoryId == categoryId.Value);

            int total      = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(total / (double)PageSize);
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var courses = await query
                .OrderBy(c => c.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .AsNoTracking()
                .ToListAsync();

            var categories = await _context.Categories.AsNoTracking().ToListAsync();

            // ── Lấy danh sách học phần sinh viên đã đăng ký ──────────────
            // Dùng HashSet<int> để check O(1) trong View
            var enrolledIds = new HashSet<int>();
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("STUDENT"))
            {
                var userId = _userManager.GetUserId(User);
                var ids = await _context.Enrollments
                    .Where(e => e.UserId == userId)
                    .Select(e => e.CourseId)
                    .ToListAsync();
                enrolledIds = ids.ToHashSet();
            }

            ViewBag.Search      = search;
            ViewBag.CategoryId  = categoryId;
            ViewBag.Categories  = categories;
            ViewBag.EnrolledIds = enrolledIds;   // ← truyền vào View
            ViewBag.Pagination  = new PaginationViewModel
            {
                CurrentPage = page,
                TotalPages  = totalPages,
                PageSize    = PageSize,
                TotalItems  = total
            };

            return View(courses);
        }

        // GET /courses/detail/5
        [HttpGet("detail/{id:int}")]
        public async Task<IActionResult> Detail(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound();
            return View(course);
        }
    }
}
