namespace CourseRegistrationApplication.Services
{
    public interface IFileUploadService
    {
        /// <summary>
        /// Upload file ảnh vào thư mục wwwroot/images/{folder}.
        /// Trả về đường dẫn tương đối (vd: /images/courses/abc.jpg) hoặc null nếu thất bại.
        /// </summary>
        Task<string?> UploadAsync(IFormFile file, string folder);

        /// <summary>
        /// Xóa file ảnh cũ khỏi wwwroot theo đường dẫn tương đối.
        /// </summary>
        void Delete(string? relativePath);
    }
}
