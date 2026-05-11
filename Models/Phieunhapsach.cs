using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Phieunhapsach
{
    public string SoPhieuNhap { get; set; } = null!;

    public decimal? TongTien { get; set; }

    public DateOnly? NgayNhap { get; set; }

    public virtual ICollection<CtPhieunhap> CtPhieunhaps { get; set; } = new List<CtPhieunhap>();
}
