using Microsoft.AspNetCore.Identity;

namespace CourseRegistrationApplication.Models
{
    /// <summary>
    /// Người dùng hệ thống — kế thừa IdentityUser, ánh xạ bảng AspNetUsers.
    /// Role gồm: "ADMIN" và "STUDENT".
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        /// <summary>Họ và tên đầy đủ của người dùng</summary>
        public string? FullName { get; set; }

        // Navigation: danh sách đăng ký học phần của người dùng này
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
