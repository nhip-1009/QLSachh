using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSachh.Models;

namespace QLSachh.Controllers
{
    public class NguoidungController : Controller
    {
        private readonly QLThuVienContext _context;

        public NguoidungController(QLThuVienContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. CHỨC NĂNG ĐĂNG NHẬP (LOGIN)
        // ==========================================
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string TenDangNhap, string MatKhau)
        {
            if (string.IsNullOrEmpty(TenDangNhap) || string.IsNullOrEmpty(MatKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ!";
                return View();
            }

            // 1. Lấy danh sách từ DB về bộ nhớ (Dùng đúng tên Nguoidungs như trong Model của bạn)
            var users = await _context.Nguoidungs.ToListAsync();

            // 2. Tìm kiếm và dùng Trim() để loại bỏ khoảng trắng ẩn của SQL
            var user = users.FirstOrDefault(u =>
                u.TenDangNhap?.Trim().ToLower() == TenDangNhap.Trim().ToLower() &&
                u.MatKhau?.Trim() == MatKhau.Trim());

            if (user != null)
            {
                // 3. Cho phép vào Admin (Trong SQL bạn vừa chèn là mã 'ADMIN')
                // Lưu ý: Nếu Model của bạn dùng thuộc tính MaNhom thì để nguyên
                if (user.MaNhom?.Trim().ToUpper() == "ADMIN")
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác!";
            return View();
        }

        // ==========================================
        // 2. CHỨC NĂNG ĐĂNG KÝ (REGISTER)
        // ==========================================
        public IActionResult Register()
        {
            ViewData["MaNhom"] = new SelectList(_context.Nhomnguoidungs, "MaNhomNguoiDung", "TenNhomNguoiDung");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Nguoidung nguoidung)
        {
            // Kiểm tra trùng tên đăng nhập (Dùng Trim để chính xác)
            var checkExist = await _context.Nguoidungs
                .AnyAsync(u => u.TenDangNhap.Trim() == nguoidung.TenDangNhap.Trim());

            if (checkExist)
            {
                ViewBag.Error = "Tên đăng nhập này đã tồn tại!";
                ViewData["MaNhom"] = new SelectList(_context.Nhomnguoidungs, "MaNhomNguoiDung", "TenNhomNguoiDung", nguoidung.MaNhom);
                return View(nguoidung);
            }

            try
            {
                // Tự tạo mã người dùng (ND001, ND002...) dựa trên mã lớn nhất
                var lastUser = await _context.Nguoidungs.OrderByDescending(u => u.MaNguoiDung).FirstOrDefaultAsync();
                int nextId = 1;
                if (lastUser != null && lastUser.MaNguoiDung.StartsWith("ND"))
                {
                    if (int.TryParse(lastUser.MaNguoiDung.Substring(2), out int currentId))
                    {
                        nextId = currentId + 1;
                    }
                }
                nguoidung.MaNguoiDung = "ND" + nextId.ToString("D3");

                _context.Nguoidungs.Add(nguoidung);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đã đăng ký tài khoản thành công!";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi hệ thống: " + ex.Message;
                ViewData["MaNhom"] = new SelectList(_context.Nhomnguoidungs, "MaNhomNguoiDung", "TenNhomNguoiDung", nguoidung.MaNhom);
                return View(nguoidung);
            }
        }

        // ==========================================
        // 3. CÁC CHỨC NĂNG QUẢN LÝ (GIỮ NGUYÊN)
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var qLThuVienContext = _context.Nguoidungs.Include(n => n.MaNhomNavigation);
            return View(await qLThuVienContext.ToListAsync());
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();
            var nguoidung = await _context.Nguoidungs
                .Include(n => n.MaNhomNavigation)
                .FirstOrDefaultAsync(m => m.MaNguoiDung == id);
            if (nguoidung == null) return NotFound();
            return View(nguoidung);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            var nguoidung = await _context.Nguoidungs.FindAsync(id);
            if (nguoidung == null) return NotFound();
            ViewData["MaNhom"] = new SelectList(_context.Nhomnguoidungs, "MaNhomNguoiDung", "TenNhomNguoiDung", nguoidung.MaNhom);
            return View(nguoidung);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("MaNguoiDung,TenNguoiDung,NgaySinh,ChucVu,TenDangNhap,MatKhau,MaNhom")] Nguoidung nguoidung)
        {
            if (id != nguoidung.MaNguoiDung) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nguoidung);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NguoidungExists(nguoidung.MaNguoiDung)) return NotFound();
                    else throw;
                }
            }
            ViewData["MaNhom"] = new SelectList(_context.Nhomnguoidungs, "MaNhomNguoiDung", "TenNhomNguoiDung", nguoidung.MaNhom);
            return View(nguoidung);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            var nguoidung = await _context.Nguoidungs
                .Include(n => n.MaNhomNavigation)
                .FirstOrDefaultAsync(m => m.MaNguoiDung == id);
            if (nguoidung == null) return NotFound();
            return View(nguoidung);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var nguoidung = await _context.Nguoidungs.FindAsync(id);
            if (nguoidung != null)
            {
                _context.Nguoidungs.Remove(nguoidung);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NguoidungExists(string id)
        {
            return _context.Nguoidungs.Any(e => e.MaNguoiDung == id);
        }
    }
}