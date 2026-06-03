using System.ComponentModel.DataAnnotations;

namespace CourseRegistrationApplication.ViewModels
{
    public class RegisterViewModel
    {
        // ── Yêu cầu: Form gồm Username, Email, Password ─────────────────────────

        [Required(ErrorMessage = "Tên đăng nhập không được để trống.")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "Tên đăng nhập từ 3 đến 50 ký tự.")]
        [RegularExpression(@"^[a-zA-Z0-9_\.]+$",
            ErrorMessage = "Chỉ được dùng chữ cái, số, dấu _ và .")]
        [Display(Name = "Tên đăng nhập (Username)")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email không được để trống.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống.")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Mật khẩu ít nhất 6 ký tự.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        [Display(Name = "Xác nhận mật khẩu")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
