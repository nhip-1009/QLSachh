using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSachh.Models;

namespace QLSachh.Controllers
{
    public class DocGiaController : Controller
    {
        private readonly QLThuVienContext _context;

        public DocGiaController(QLThuVienContext context)
        {
            _context = context;
        }

        // 1. DANH SÁCH ĐỘC GIẢ
        public async Task<IActionResult> Index()
        {
            // Trong Context của mày là 'Docgia' (không có s)
            var list = await _context.Docgia.Include(d => d.MaLoaiDocGiaNavigation).ToListAsync();
            return View(list);
        }

        // 2. TẠO MỚI ĐỘC GIẢ (GET)
        public IActionResult Create()
        {
            // Trong Context là 'Loaidocgia'
            ViewBag.MaLoaiDocGia = new SelectList(_context.Loaidocgia, "MaLoaiDocGia", "TenLoaiDocGia");
            return View();
        }

        // 3. TẠO MỚI ĐỘC GIẢ (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Docgia docGia)
        {
            if (ModelState.IsValid)
            {
                // Tự động tính ngày hết hạn dựa trên tham số (nếu có) hoặc mặc định 6 tháng
                docGia.NgayLapThe = DateOnly.FromDateTime(DateTime.Now);
                docGia.NgayHetHan = docGia.NgayLapThe.Value.AddMonths(6);
                docGia.TongNo = 0;

                _context.Docgia.Add(docGia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MaLoaiDocGia = new SelectList(_context.Loaidocgia, "MaLoaiDocGia", "TenLoaiDocGia", docGia.MaLoaiDocGia);
            return View(docGia);
        }
    }
}