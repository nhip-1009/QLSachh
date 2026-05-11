using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Nhomnguoidung
{
    public string MaNhomNguoiDung { get; set; } = null!;

    public string? TenNhomNguoiDung { get; set; }

    public virtual ICollection<Nguoidung> Nguoidungs { get; set; } = new List<Nguoidung>();

    public virtual ICollection<Chucnang> MaChucNangs { get; set; } = new List<Chucnang>();
}
