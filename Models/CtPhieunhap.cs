using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class CtPhieunhap
{
    public string SoPhieuNhap { get; set; } = null!;

    public int MaSach { get; set; }

    public int? SoLuongNhap { get; set; }

    public decimal? DonGia { get; set; }

    public decimal? ThanhTien { get; set; }

    public virtual Sach MaSachNavigation { get; set; } = null!;

    public virtual Phieunhapsach SoPhieuNhapNavigation { get; set; } = null!;
}
