using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSachh.Models;

namespace QLSachh.Controllers
{
    public class AdminController : Controller
    {
        private readonly QLThuVienContext _context;

        public AdminController(QLThuVienContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Thống kê số lượng (Dựa trên tên DbSet trong QLThuVienContext)
            ViewBag.TongDauSach = await _context.Saches.CountAsync();

            // Lưu ý: Trong Context của bạn bảng Độc giả tên là 'Docgia' (không có s)
            ViewBag.TongDocGia = await _context.Docgia.CountAsync();

            ViewBag.DangMuon = await _context.Phieumuontras.CountAsync(p => p.NgayTra == null);
            ViewBag.PhieuThu = await _context.Phieuthus.CountAsync();

            // 2. Lấy 5 phiếu mượn mới nhất để hiển thị ở bảng dưới
            var lichSuMuon = await _context.Phieumuontras
                .Include(p => p.MaDocGiaNavigation) // Load thông tin tên độc giả
                .OrderByDescending(p => p.NgayMuon)
                .Take(5)
                .ToListAsync();

            return View(lichSuMuon);
        }
    }
}