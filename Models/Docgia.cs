using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Docgia
{
    public string MaDocGia { get; set; } = null!;

    public string? TenDocGia { get; set; }

    public string? MaLoaiDocGia { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? DiaChi { get; set; }

    public string? Email { get; set; }

    public DateOnly? NgayLapThe { get; set; }

    public DateOnly? NgayHetHan { get; set; }

    public decimal? TongNo { get; set; }

    public virtual Loaidocgia? MaLoaiDocGiaNavigation { get; set; }

    public virtual ICollection<Phieumuontra> Phieumuontras { get; set; } = new List<Phieumuontra>();

    public virtual ICollection<Phieuthu> Phieuthus { get; set; } = new List<Phieuthu>();
}
