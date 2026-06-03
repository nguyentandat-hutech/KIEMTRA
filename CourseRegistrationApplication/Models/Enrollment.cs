using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseRegistrationApplication.Models
{
    /// <summary>
    /// Đăng ký học phần — liên kết giữa ApplicationUser (AspNetUsers) và Course.
    /// Ánh xạ bảng: Enrollments
    /// </summary>
    public class Enrollment
    {
        // ── Primary Key ──────────────────────────────────────────────────────────
        [Key]
        public int Id { get; set; }

        // ── Foreign Key → AspNetUsers ────────────────────────────────────────────
        [Required]
        public string UserId { get; set; } = string.Empty;

        // ── Foreign Key → Courses ────────────────────────────────────────────────
        [Required(ErrorMessage = "Vui lòng chọn học phần.")]
        [Display(Name = "Học phần")]
        public int CourseId { get; set; }

        // ── Properties ──────────────────────────────────────────────────────────
        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Ngày đăng ký")]
        public DateTime EnrollDate { get; set; } = DateTime.Now;

        // ── Navigation ──────────────────────────────────────────────────────────
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [ForeignKey(nameof(CourseId))]
        public Course? Course { get; set; }
    }
}
