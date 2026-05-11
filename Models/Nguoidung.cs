using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Nguoidung
{
    public string MaNguoiDung { get; set; } = null!;

    public string? TenNguoiDung { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? ChucVu { get; set; }

    public string? TenDangNhap { get; set; }

    public string? MatKhau { get; set; }

    public string? MaNhom { get; set; }

    public virtual Nhomnguoidung? MaNhomNavigation { get; set; }
}
