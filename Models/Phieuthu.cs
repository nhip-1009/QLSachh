using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Phieuthu
{
    public string SoPhieuThu { get; set; } = null!;

    public string? MaDocGia { get; set; }

    public decimal? SoTienThu { get; set; }

    public DateOnly? NgayLap { get; set; }

    public virtual Docgia? MaDocGiaNavigation { get; set; }
}
