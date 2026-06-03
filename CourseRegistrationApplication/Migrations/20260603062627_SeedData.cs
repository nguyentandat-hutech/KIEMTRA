using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CourseRegistrationApplication.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Đại cương" },
                    { 2, "Cơ sở ngành" },
                    { 3, "Chuyên ngành" },
                    { 4, "Tự chọn" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CategoryId", "Credits", "Image", "Lecturer", "Name" },
                values: new object[,]
                {
                    { 1, 1, 3, "https://images.unsplash.com/photo-1635070041078-e363dbe005cb?w=400&h=140&fit=crop", "TS. Nguyễn Văn An", "Toán cao cấp A1" },
                    { 2, 1, 3, "https://images.unsplash.com/photo-1636466497217-26a8cbeaf0aa?w=400&h=140&fit=crop", "PGS. Trần Thị Bình", "Vật lý đại cương" },
                    { 3, 1, 2, "https://images.unsplash.com/photo-1532094349884-543bc11b234d?w=400&h=140&fit=crop", "TS. Lê Minh Châu", "Hóa học đại cương" },
                    { 4, 2, 3, "https://images.unsplash.com/photo-1587620962725-abab7fe55159?w=400&h=140&fit=crop", "ThS. Phạm Quốc Dũng", "Nhập môn lập trình" },
                    { 5, 2, 4, "https://images.unsplash.com/photo-1516116216624-53e697fedbea?w=400&h=140&fit=crop", "PGS. Hoàng Thị Lan", "Cấu trúc dữ liệu và giải thuật" },
                    { 6, 2, 3, "https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=400&h=140&fit=crop", "TS. Vũ Đình Mạnh", "Hệ quản trị cơ sở dữ liệu" },
                    { 7, 2, 3, "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?w=400&h=140&fit=crop", "TS. Đặng Thị Nga", "Mạng máy tính" },
                    { 8, 3, 4, "https://images.unsplash.com/photo-1547658719-da2b51169166?w=400&h=140&fit=crop", "ThS. Ngô Thành Phong", "Lập trình Web nâng cao" },
                    { 9, 3, 4, "https://images.unsplash.com/photo-1677442135703-1787eea5ce01?w=400&h=140&fit=crop", "GS. Trịnh Văn Quân", "Trí tuệ nhân tạo" },
                    { 10, 3, 3, "https://images.unsplash.com/photo-1512941937669-90a1b58e7e9c?w=400&h=140&fit=crop", "ThS. Bùi Thị Hoa", "Phát triển ứng dụng di động" },
                    { 11, 4, 2, "https://images.unsplash.com/photo-1475721027785-f74eccf877e2?w=400&h=140&fit=crop", "ThS. Cao Minh Sơn", "Kỹ năng thuyết trình" },
                    { 12, 4, 2, "https://images.unsplash.com/photo-1434030216411-0b793f4b4173?w=400&h=140&fit=crop", "TS. Đinh Thị Tuyết", "Tiếng Anh chuyên ngành CNTT" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
