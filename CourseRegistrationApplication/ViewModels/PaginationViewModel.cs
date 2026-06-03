namespace CourseRegistrationApplication.ViewModels
{
    /// <summary>
    /// ViewModel dùng để truyền dữ liệu phân trang từ Controller ra View.
    /// </summary>
    public class PaginationViewModel
    {
        /// <summary>Trang hiện tại (bắt đầu từ 1)</summary>
        public int CurrentPage { get; set; }

        /// <summary>Tổng số trang</summary>
        public int TotalPages { get; set; }

        /// <summary>Số phần tử mỗi trang</summary>
        public int PageSize { get; set; }

        /// <summary>Tổng số phần tử</summary>
        public int TotalItems { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage     => CurrentPage < TotalPages;
    }
}
