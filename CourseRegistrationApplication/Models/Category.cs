using System.ComponentModel.DataAnnotations;

namespace CourseRegistrationApplication.Models
{
    /// <summary>
    /// Danh mục học phần (ví dụ: Đại cương, Chuyên ngành...).
    /// Ánh xạ bảng: Categories
    /// </summary>
    public class Category
    {
        // ── Primary Key ──────────────────────────────────────────────────────────
        [Key]
        public int Id { get; set; }

        // ── Properties ──────────────────────────────────────────────────────────
        [Required(ErrorMessage = "Tên danh mục không được để trống.")]
        [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự.")]
        [Display(Name = "Tên danh mục")]
        public string Name { get; set; } = string.Empty;

        // ── Navigation ──────────────────────────────────────────────────────────
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
