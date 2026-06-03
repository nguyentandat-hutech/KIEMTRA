using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseRegistrationApplication.ViewModels
{
    /// <summary>
    /// ViewModel dùng chung cho cả Create và Edit Course (Admin).
    /// </summary>
    public class CourseFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên học phần không được để trống.")]
        [StringLength(200, ErrorMessage = "Tên tối đa 200 ký tự.")]
        [Display(Name = "Tên học phần")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số tín chỉ không được để trống.")]
        [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10.")]
        [Display(Name = "Số tín chỉ")]
        public int Credits { get; set; }

        [Required(ErrorMessage = "Tên giảng viên không được để trống.")]
        [StringLength(150, ErrorMessage = "Tên giảng viên tối đa 150 ký tự.")]
        [Display(Name = "Giảng viên")]
        public string Lecturer { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        /// <summary>File ảnh mới do người dùng chọn (không bắt buộc)</summary>
        [Display(Name = "Hình ảnh")]
        public IFormFile? ImageFile { get; set; }

        /// <summary>Đường dẫn ảnh hiện tại (dùng khi Edit để hiện preview)</summary>
        public string? ExistingImage { get; set; }

        /// <summary>Danh sách danh mục để render dropdown</summary>
        public List<SelectListItem> Categories { get; set; } = new();
    }
}
