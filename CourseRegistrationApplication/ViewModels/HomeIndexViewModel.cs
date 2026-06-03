using CourseRegistrationApplication.Models;

namespace CourseRegistrationApplication.ViewModels
{
    /// <summary>
    /// ViewModel cho trang Home/Index — danh sách học phần có phân trang.
    /// </summary>
    public class HomeIndexViewModel
    {
        /// <summary>Danh sách học phần của trang hiện tại</summary>
        public List<Course> Courses { get; set; } = new();

        /// <summary>Thông tin phân trang</summary>
        public PaginationViewModel Pagination { get; set; } = new();
    }
}
