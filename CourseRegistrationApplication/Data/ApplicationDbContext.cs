using CourseRegistrationApplication.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApplication.Data
{
    /// <summary>
    /// DbContext chính của ứng dụng.
    /// Kế thừa IdentityDbContext để tích hợp sẵn các bảng Identity:
    ///   AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims...
    /// Kiểu User tùy chỉnh: <see cref="ApplicationUser"/>
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // ── DbSet (chỉ 3 bảng theo yêu cầu) ────────────────────────────────────
        public DbSet<Category>   Categories  { get; set; }
        public DbSet<Course>     Courses     { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // BẮT BUỘC gọi base để Identity tạo đủ bảng của nó
            base.OnModelCreating(builder);

            // ════════════════════════════════════════════════════════════════════
            // SEED: 2 Role theo yêu cầu — ADMIN và STUDENT
            // ════════════════════════════════════════════════════════════════════
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id             = "role-admin",
                    Name           = "ADMIN",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id             = "role-student",
                    Name           = "STUDENT",
                    NormalizedName = "STUDENT"
                }
            );

            // ════════════════════════════════════════════════════════════════════
            // Fluent API — Bảng Categories
            // ════════════════════════════════════════════════════════════════════
            builder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                // ── Seed: 4 danh mục học phần ──────────────────────────────────
                entity.HasData(
                    new Category { Id = 1, Name = "Đại cương" },
                    new Category { Id = 2, Name = "Cơ sở ngành" },
                    new Category { Id = 3, Name = "Chuyên ngành" },
                    new Category { Id = 4, Name = "Tự chọn" }
                );
            });

            // ════════════════════════════════════════════════════════════════════
            // Fluent API — Bảng Courses
            // ════════════════════════════════════════════════════════════════════
            builder.Entity<Course>(entity =>
            {
                entity.ToTable("Courses");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(c => c.Lecturer)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(c => c.Image)
                      .HasMaxLength(500);

                entity.Property(c => c.Credits)
                      .IsRequired();

                // Quan hệ Course ── (N:1) ──▶ Category
                // Restrict: không cho xóa Category khi còn Course tham chiếu
                entity.HasOne(c => c.Category)
                      .WithMany(cat => cat.Courses)
                      .HasForeignKey(c => c.CategoryId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);

                // ── Seed: 12 học phần mẫu ──────────────────────────────────────
                entity.HasData(
                    // Đại cương (CategoryId = 1)
                    new Course
                    {
                        Id         = 1,
                        Name       = "Toán cao cấp A1",
                        Credits    = 3,
                        Lecturer   = "TS. Nguyễn Văn An",
                        CategoryId = 1,
                        Image      = "https://images.unsplash.com/photo-1635070041078-e363dbe005cb?w=400&h=140&fit=crop"
                    },
                    new Course
                    {
                        Id         = 2,
                        Name       = "Vật lý đại cương",
                        Credits    = 3,
                        Lecturer   = "PGS. Trần Thị Bình",
                        CategoryId = 1,
                        Image      = "https://images.unsplash.com/photo-1636466497217-26a8cbeaf0aa?w=400&h=140&fit=crop"
                    },
                    new Course
                    {
                        Id         = 3,
                        Name       = "Hóa học đại cương",
                        Credits    = 2,
                        Lecturer   = "TS. Lê Minh Châu",
                        CategoryId = 1,
                        Image      = "https://images.unsplash.com/photo-1532094349884-543bc11b234d?w=400&h=140&fit=crop"
                    },

                    // Cơ sở ngành (CategoryId = 2)
                    new Course
                    {
                        Id         = 4,
                        Name       = "Nhập môn lập trình",
                        Credits    = 3,
                        Lecturer   = "ThS. Phạm Quốc Dũng",
                        CategoryId = 2,
                        Image      = "https://images.unsplash.com/photo-1587620962725-abab7fe55159?w=400&h=140&fit=crop"
                    },
                    new Course
                    {
                        Id         = 5,
                        Name       = "Cấu trúc dữ liệu và giải thuật",
                        Credits    = 4,
                        Lecturer   = "PGS. Hoàng Thị Lan",
                        CategoryId = 2,
                        Image      = "https://images.unsplash.com/photo-1516116216624-53e697fedbea?w=400&h=140&fit=crop"
                    },
                    new Course
                    {
                        Id         = 6,
                        Name       = "Hệ quản trị cơ sở dữ liệu",
                        Credits    = 3,
                        Lecturer   = "TS. Vũ Đình Mạnh",
                        CategoryId = 2,
                        Image      = "https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=400&h=140&fit=crop"
                    },
                    new Course
                    {
                        Id         = 7,
                        Name       = "Mạng máy tính",
                        Credits    = 3,
                        Lecturer   = "TS. Đặng Thị Nga",
                        CategoryId = 2,
                        Image      = "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?w=400&h=140&fit=crop"
                    },

                    // Chuyên ngành (CategoryId = 3)
                    new Course
                    {
                        Id         = 8,
                        Name       = "Lập trình Web nâng cao",
                        Credits    = 4,
                        Lecturer   = "ThS. Ngô Thành Phong",
                        CategoryId = 3,
                        Image      = "https://images.unsplash.com/photo-1547658719-da2b51169166?w=400&h=140&fit=crop"
                    },
                    new Course
                    {
                        Id         = 9,
                        Name       = "Trí tuệ nhân tạo",
                        Credits    = 4,
                        Lecturer   = "GS. Trịnh Văn Quân",
                        CategoryId = 3,
                        Image      = "https://images.unsplash.com/photo-1677442135703-1787eea5ce01?w=400&h=140&fit=crop"
                    },
                    new Course
                    {
                        Id         = 10,
                        Name       = "Phát triển ứng dụng di động",
                        Credits    = 3,
                        Lecturer   = "ThS. Bùi Thị Hoa",
                        CategoryId = 3,
                        Image      = "https://images.unsplash.com/photo-1512941937669-90a1b58e7e9c?w=400&h=140&fit=crop"
                    },

                    // Tự chọn (CategoryId = 4)
                    new Course
                    {
                        Id         = 11,
                        Name       = "Kỹ năng thuyết trình",
                        Credits    = 2,
                        Lecturer   = "ThS. Cao Minh Sơn",
                        CategoryId = 4,
                        Image      = "https://images.unsplash.com/photo-1475721027785-f74eccf877e2?w=400&h=140&fit=crop"
                    },
                    new Course
                    {
                        Id         = 12,
                        Name       = "Tiếng Anh chuyên ngành CNTT",
                        Credits    = 2,
                        Lecturer   = "TS. Đinh Thị Tuyết",
                        CategoryId = 4,
                        Image      = "https://images.unsplash.com/photo-1434030216411-0b793f4b4173?w=400&h=140&fit=crop"
                    }
                );
            });

            // ════════════════════════════════════════════════════════════════════
            // Fluent API — Bảng Enrollments
            // ════════════════════════════════════════════════════════════════════
            builder.Entity<Enrollment>(entity =>
            {
                entity.ToTable("Enrollments");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.EnrollDate)
                      .IsRequired()
                      .HasDefaultValueSql("GETDATE()");

                // Ràng buộc UNIQUE: mỗi sinh viên chỉ đăng ký 1 lần / học phần
                entity.HasIndex(e => new { e.UserId, e.CourseId })
                      .IsUnique()
                      .HasDatabaseName("UQ_Enrollment_User_Course");

                // Quan hệ Enrollment ── (N:1) ──▶ ApplicationUser (AspNetUsers)
                // Cascade: xóa User thì xóa toàn bộ Enrollment của user đó
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Enrollments)
                      .HasForeignKey(e => e.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);

                // Quan hệ Enrollment ── (N:1) ──▶ Course
                // Restrict: không cho xóa Course khi còn sinh viên đã đăng ký
                entity.HasOne(e => e.Course)
                      .WithMany(c => c.Enrollments)
                      .HasForeignKey(e => e.CourseId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
