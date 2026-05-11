using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class CtBcluotmuontheotheloai
{
    public string MaBaoCao { get; set; } = null!;

    public string MaTheLoai { get; set; } = null!;

    public int? SoLuotMuon { get; set; }

    public double? TiLe { get; set; }

    public virtual Bcluotmuontheotheloai MaBaoCaoNavigation { get; set; } = null!;

    public virtual Theloai MaTheLoaiNavigation { get; set; } = null!;
}
