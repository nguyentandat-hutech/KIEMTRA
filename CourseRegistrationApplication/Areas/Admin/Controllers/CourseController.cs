using CourseRegistrationApplication.Data;
using CourseRegistrationApplication.Models;
using CourseRegistrationApplication.Services;
using CourseRegistrationApplication.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApplication.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN")]
    [Route("admin/[controller]/[action]")]
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext  _context;
        private readonly IFileUploadService    _fileUpload;
        private const int PageSize = 8;

        public CourseController(ApplicationDbContext context, IFileUploadService fileUpload)
        {
            _context    = context;
            _fileUpload = fileUpload;
        }

        // ════════════════════════════════════════════════════════
        // GET  /admin/course/index?page=N
        // Danh sách tất cả học phần
        // ════════════════════════════════════════════════════════
        [HttpGet("/admin/course")]
        [HttpGet("/admin/course/index")]
        public async Task<IActionResult> Index(int page = 1, string? search = null)
        {
            var query = _context.Courses
                .Include(c => c.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.Name.Contains(search) || c.Lecturer.Contains(search));

            int total      = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(total / (double)PageSize);
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var courses = await query
                .OrderByDescending(c => c.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Search     = search;
            ViewBag.Page       = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Total      = total;
            return View(courses);
        }

        // ════════════════════════════════════════════════════════
        // GET  /admin/course/create
        // ════════════════════════════════════════════════════════
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new CourseFormViewModel
            {
                Categories = await GetCategorySelectListAsync()
            };
            return View(vm);
        }

        // ════════════════════════════════════════════════════════
        // POST /admin/course/create
        // ════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = await GetCategorySelectListAsync();
                return View(vm);
            }

            string? imagePath = null;
            try
            {
                if (vm.ImageFile != null)
                    imagePath = await _fileUpload.UploadAsync(vm.ImageFile, "courses");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(vm.ImageFile), ex.Message);
                vm.Categories = await GetCategorySelectListAsync();
                return View(vm);
            }

            var course = new Course
            {
                Name       = vm.Name,
                Credits    = vm.Credits,
                Lecturer   = vm.Lecturer,
                CategoryId = vm.CategoryId,
                Image      = imagePath
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã thêm học phần \"{course.Name}\" thành công.";
            return RedirectToAction(nameof(Index));
        }

        // ════════════════════════════════════════════════════════
        // GET  /admin/course/edit/5
        // ════════════════════════════════════════════════════════
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            var vm = new CourseFormViewModel
            {
                Id            = course.Id,
                Name          = course.Name,
                Credits       = course.Credits,
                Lecturer      = course.Lecturer,
                CategoryId    = course.CategoryId,
                ExistingImage = course.Image,
                Categories    = await GetCategorySelectListAsync(course.CategoryId)
            };
            return View(vm);
        }

        // ════════════════════════════════════════════════════════
        // POST /admin/course/edit/5
        // ════════════════════════════════════════════════════════
        [HttpPost("{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseFormViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.Categories = await GetCategorySelectListAsync(vm.CategoryId);
                return View(vm);
            }

            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            // Xử lý ảnh mới
            if (vm.ImageFile != null)
            {
                try
                {
                    var newPath = await _fileUpload.UploadAsync(vm.ImageFile, "courses");
                    _fileUpload.Delete(course.Image);   // xóa ảnh cũ (nếu là file local)
                    course.Image = newPath;
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(nameof(vm.ImageFile), ex.Message);
                    vm.ExistingImage = course.Image;
                    vm.Categories    = await GetCategorySelectListAsync(vm.CategoryId);
                    return View(vm);
                }
            }

            course.Name       = vm.Name;
            course.Credits    = vm.Credits;
            course.Lecturer   = vm.Lecturer;
            course.CategoryId = vm.CategoryId;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật học phần \"{course.Name}\" thành công.";
            return RedirectToAction(nameof(Index));
        }

        // ════════════════════════════════════════════════════════
        // GET  /admin/course/delete/5
        // Trang xác nhận xóa
        // ════════════════════════════════════════════════════════
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return NotFound();
            return View(course);
        }

        // ════════════════════════════════════════════════════════
        // POST /admin/course/delete/5
        // Thực hiện xóa
        // ════════════════════════════════════════════════════════
        [HttpPost("{id:int}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            // Kiểm tra xem có Enrollment nào đang tham chiếu không
            bool hasEnrollments = await _context.Enrollments.AnyAsync(e => e.CourseId == id);
            if (hasEnrollments)
            {
                TempData["Error"] = $"Không thể xóa học phần \"{course.Name}\" vì có sinh viên đã đăng ký.";
                return RedirectToAction(nameof(Index));
            }

            _fileUpload.Delete(course.Image);   // xóa ảnh local nếu có
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã xóa học phần \"{course.Name}\" thành công.";
            return RedirectToAction(nameof(Index));
        }

        // ════════════════════════════════════════════════════════
        // Helper: lấy SelectList danh mục
        // ════════════════════════════════════════════════════════
        private async Task<List<SelectListItem>> GetCategorySelectListAsync(int? selectedId = null)
        {
            var cats = await _context.Categories.AsNoTracking().ToListAsync();
            return cats.Select(c => new SelectListItem
            {
                Value    = c.Id.ToString(),
                Text     = c.Name,
                Selected = c.Id == selectedId
            }).ToList();
        }
    }
}
