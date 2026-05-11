using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSachh.Models;

namespace QLSachh.Controllers
{
    public class PhieuThuController : Controller
    {
        private readonly QLThuVienContext _context;

        public PhieuThuController(QLThuVienContext context)
        {
            _context = context;
        }

        // 1. DANH SÁCH PHIẾU THU
        public async Task<IActionResult> Index()
        {
            // Kết nối với bảng Docgia để lấy tên người nộp
            var list = await _context.Phieuthus.Include(p => p.MaDocGiaNavigation).ToListAsync();
            return View(list);
        }

        // 2. LẬP PHIẾU THU MỚI (GET)
        public IActionResult Create()
        {
            // Chỉ lấy những độc giả đang có nợ (> 0) để lập phiếu thu
            ViewBag.MaDocGia = new SelectList(_context.Docgia.Where(d => d.TongNo > 0), "MaDocGia", "TenDocGia");
            return View();
        }

        // 3. XỬ LÝ LẬP PHIẾU THU (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Phieuthu phieuThu)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. Gán ngày lập phiếu là ngày hiện tại
                        phieuThu.NgayLap = DateOnly.FromDateTime(DateTime.Now);

                        // 2. Cập nhật số nợ của Độc giả
                        var docGia = await _context.Docgia.FindAsync(phieuThu.MaDocGia);
                        if (docGia != null)
                        {
                            // Trừ nợ: Nợ mới = Nợ cũ - Số tiền thu
                            docGia.TongNo = (docGia.TongNo ?? 0) - (phieuThu.SoTienThu ?? 0);

                            // Đảm bảo nợ không bị âm (tùy quy định, thường thì thu không quá nợ)
                            if (docGia.TongNo < 0) docGia.TongNo = 0;
                        }

                        _context.Phieuthus.Add(phieuThu);
                        await _context.SaveChangesAsync();

                        transaction.Commit();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Có lỗi xảy ra khi xử lý thu tiền!");
                    }
                }
            }
            ViewBag.MaDocGia = new SelectList(_context.Docgia, "MaDocGia", "TenDocGia", phieuThu.MaDocGia);
            return View(phieuThu);
        }
    }
}