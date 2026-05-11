using Microsoft.EntityFrameworkCore;
// Lưu ý: Thay 'QLSachh.Models' bằng Namespace chính xác nếu bạn đặt tên khác
using QLSachh.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình dịch vụ MVC (Có sẵn)
builder.Services.AddControllersWithViews();

// 2. KẾT NỐI DATABASE: Đăng ký QLThuVienContext
builder.Services.AddDbContext<QLThuVienContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 3. THIẾT LẬP ĐƯỜNG DẪN MẶC ĐỊNH
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();