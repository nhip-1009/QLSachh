using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSachh.Models;
using System.Dynamic; // Thêm thư viện này nếu cần

namespace QLSachh.Controllers
{
    public class DanhMucController : Controller
    {
        private readonly QLThuVienContext _context;

        public DanhMucController(QLThuVienContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy dữ liệu và ép vào danh sách DanhMucVM
            var dsTheLoai = await _context.Theloais
                .Select(tl => new DanhMucVM
                {
                    TenTheLoai = tl.TenTheLoai ?? "Chưa có tên",
                    // Nếu .Sachs bị đỏ, hãy thay bằng tên bảng Sách trong Context của mày
                    SoLuongSach = 0
                }).ToListAsync();

            ViewBag.DsTheLoai = dsTheLoai;

            // Kiểm tra: Nếu 'Tacgias' đỏ -> đổi thành 'Tacgia'
            ViewBag.DsTacGia = await _context.Tacgia.ToListAsync();

            return View();
        }
    }
}