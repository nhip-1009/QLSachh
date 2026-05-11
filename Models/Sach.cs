using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Sach
{
    public int MaSach { get; set; }

    public string? MaTuaSach { get; set; }

    public int? SoLuong { get; set; }

    public int? SoLuongConLai { get; set; }

    public decimal? DonGia { get; set; }

    public int? NamXb { get; set; }

    public string? NhaXb { get; set; }

    public string? MoTa { get; set; }

    public string? AnhBia { get; set; }

    public virtual ICollection<CtPhieunhap> CtPhieunhaps { get; set; } = new List<CtPhieunhap>();

    public virtual ICollection<Cuonsach> Cuonsaches { get; set; } = new List<Cuonsach>();

    public virtual Tuasach? MaTuaSachNavigation { get; set; }
}
