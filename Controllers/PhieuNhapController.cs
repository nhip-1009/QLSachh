using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSachh.Models;

namespace QLSachh.Controllers
{
    public class PhieuNhapController : Controller
    {
        private readonly QLThuVienContext _context;

        public PhieuNhapController(QLThuVienContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            // Sửa thành Phieunhapsaches (đúng theo DbSet của mày)
            var list = await _context.Phieunhapsaches.OrderByDescending(x => x.NgayNhap).ToListAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            // Sửa thành Saches
            ViewBag.ListSach = _context.Saches.Include(s => s.MaTuaSachNavigation).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Phieunhapsach phieu, List<CtPhieunhap> chiTiets)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // Sửa lỗi DateOnly
                    phieu.NgayNhap = DateOnly.FromDateTime(DateTime.Now);

                    _context.Phieunhapsaches.Add(phieu);
                    await _context.SaveChangesAsync();

                    decimal tongTien = 0;
                    foreach (var item in chiTiets)
                    {
                        item.SoPhieuNhap = phieu.SoPhieuNhap;
                        _context.CtPhieunhaps.Add(item); // Sửa thành CtPhieunhaps

                        tongTien += (item.SoLuongNhap ?? 0) * (item.DonGia ?? 0);

                        var sach = await _context.Saches.FindAsync(item.MaSach); // Sửa thành Saches
                        if (sach != null)
                        {
                            sach.SoLuong = (sach.SoLuong ?? 0) + (item.SoLuongNhap ?? 0);
                            sach.SoLuongConLai = (sach.SoLuongConLai ?? 0) + (item.SoLuongNhap ?? 0);
                        }
                    }

                    phieu.TongTien = tongTien;
                    await _context.SaveChangesAsync();
                    transaction.Commit();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    ViewBag.ListSach = _context.Saches.Include(s => s.MaTuaSachNavigation).ToList();
                    return View(phieu);
                }
            }
        }
    }
}