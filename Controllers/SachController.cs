using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSachh.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Authorization;

namespace QLSachh.Controllers
{
    [AllowAnonymous]
    public class SachController : Controller
    {
        private readonly QLThuVienContext _context;

        public SachController(QLThuVienContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var qLThuVienContext = _context.Saches
                .Include(s => s.MaTuaSachNavigation)
                .ThenInclude(t => t.MaTheLoaiNavigation);
            return View(await qLThuVienContext.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // THÊM THAM SỐ: string TenTheLoaiMoi để nhận dữ liệu từ ô nhập tay
        public async Task<IActionResult> Create([Bind("MaSach,SoLuong,DonGia,NamXb,NhaXb,MoTa")] Sach sach, IFormFile fAnhBia, string TenSachMoi, string TenTheLoaiMoi)
        {
            // --- BƯỚC 1: XỬ LÝ THỂ LOẠI NHẬP TAY ---
            string maTheLoaiHienTai = "TL01"; // Mặc định nếu không nhập gì

            if (!string.IsNullOrEmpty(TenTheLoaiMoi))
            {
                // Kiểm tra tên thể loại này đã có trong DB chưa
                var theLoaiDaCo = await _context.Theloais.FirstOrDefaultAsync(tl => tl.TenTheLoai == TenTheLoaiMoi);

                if (theLoaiDaCo == null)
                {
                    // Nếu chưa có thì tự tạo mới
                    var theLoaiMoi = new Theloai
                    {
                        MaTheLoai = "TL" + DateTime.Now.Ticks.ToString().Substring(14),
                        TenTheLoai = TenTheLoaiMoi
                    };
                    _context.Theloais.Add(theLoaiMoi);
                    maTheLoaiHienTai = theLoaiMoi.MaTheLoai;
                }
                else
                {
                    maTheLoaiHienTai = theLoaiDaCo.MaTheLoai;
                }
            }

            // --- BƯỚC 2: XỬ LÝ TỰA SÁCH NHẬP TAY ---
            if (!string.IsNullOrEmpty(TenSachMoi))
            {
                var tuaSach = await _context.Tuasaches.FirstOrDefaultAsync(t => t.TenTuaSach == TenSachMoi);
                if (tuaSach == null)
                {
                    tuaSach = new Tuasach
                    {
                        MaTuaSach = "TS" + DateTime.Now.Ticks.ToString().Substring(12),
                        TenTuaSach = TenSachMoi,
                        MaTheLoai = maTheLoaiHienTai // Gắn mã thể loại vừa xử lý ở trên
                    };
                    _context.Tuasaches.Add(tuaSach);
                }
                sach.MaTuaSach = tuaSach.MaTuaSach;
            }

            // Xóa validation cho các trường liên kết để không bị báo lỗi giả
            ModelState.Remove("MaTuaSach");
            ModelState.Remove("MaTuaSachNavigation");

            if (ModelState.IsValid)
            {
                // --- BƯỚC 3: LƯU ẢNH BÌA ---
                if (fAnhBia != null && fAnhBia.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(fAnhBia.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await fAnhBia.CopyToAsync(stream);
                    }
                    sach.AnhBia = fileName;
                }

                sach.SoLuongConLai = sach.SoLuong;
                _context.Add(sach);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sach);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sach = await _context.Saches.FindAsync(id);
            if (sach != null) _context.Saches.Remove(sach);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}