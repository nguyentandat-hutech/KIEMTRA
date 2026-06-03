using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseRegistrationApplication.Models
{
    /// <summary>
    /// Học phần (môn học) trong hệ thống đăng ký.
    /// Ánh xạ bảng: Courses
    /// </summary>
    public class Course
    {
        // ── Primary Key ──────────────────────────────────────────────────────────
        [Key]
        public int Id { get; set; }

        // ── Properties ──────────────────────────────────────────────────────────
        [Required(ErrorMessage = "Tên học phần không được để trống.")]
        [StringLength(200, ErrorMessage = "Tên học phần tối đa 200 ký tự.")]
        [Display(Name = "Tên học phần")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Hình ảnh")]
        [StringLength(500)]
        public string? Image { get; set; }

        [Required(ErrorMessage = "Số tín chỉ không được để trống.")]
        [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10.")]
        [Display(Name = "Số tín chỉ")]
        public int Credits { get; set; }

        [Required(ErrorMessage = "Tên giảng viên không được để trống.")]
        [StringLength(150, ErrorMessage = "Tên giảng viên tối đa 150 ký tự.")]
        [Display(Name = "Giảng viên")]
        public string Lecturer { get; set; } = string.Empty;

        // ── Foreign Key ──────────────────────────────────────────────────────────
        [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        // ── Navigation ──────────────────────────────────────────────────────────
        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
