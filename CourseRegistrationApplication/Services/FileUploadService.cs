namespace CourseRegistrationApplication.Services
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;

        // Các định dạng file ảnh được phép upload
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        // Giới hạn kích thước: 5 MB
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public FileUploadService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> UploadAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                return null;

            // Kiểm tra kích thước
            if (file.Length > MaxFileSizeBytes)
                throw new InvalidOperationException("Kích thước file không được vượt quá 5 MB.");

            // Kiểm tra định dạng
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                throw new InvalidOperationException($"Chỉ chấp nhận file ảnh: {string.Join(", ", AllowedExtensions)}");

            // Tạo thư mục nếu chưa có
            var uploadDir = Path.Combine(_env.WebRootPath, "images", folder);
            Directory.CreateDirectory(uploadDir);

            // Tạo tên file unique để tránh trùng lặp
            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadDir, fileName);

            // Lưu file
            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            // Trả về đường dẫn tương đối (dùng trong <img src="">)
            return $"/images/{folder}/{fileName}";
        }

        public void Delete(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            // Không xóa ảnh từ nguồn ngoài (URL http/https từ seed data)
            if (relativePath.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return;

            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
