using CourseRegistrationApplication.Data;
using CourseRegistrationApplication.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Số học phần tối đa mỗi trang
        private const int PageSize = 5;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /  hoặc  /?page=N
        public async Task<IActionResult> Index(int page = 1)
        {
            // Đảm bảo page không âm / không bằng 0
            if (page < 1) page = 1;

            // Tổng số học phần
            int totalItems = await _context.Courses.CountAsync();

            // Tổng số trang (làm tròn lên)
            int totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            // Giới hạn page không vượt quá totalPages
            if (totalPages > 0 && page > totalPages) page = totalPages;

            // Lấy dữ liệu trang hiện tại, kèm Category
            var courses = await _context.Courses
                .Include(c => c.Category)
                .OrderBy(c => c.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .AsNoTracking()
                .ToListAsync();

            var viewModel = new HomeIndexViewModel
            {
                Courses = courses,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages  = totalPages,
                    PageSize    = PageSize,
                    TotalItems  = totalItems
                }
            };

            return View(viewModel);
        }
    }
}
