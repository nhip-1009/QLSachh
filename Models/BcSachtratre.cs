using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class BcSachtratre
{
    public DateOnly Ngay { get; set; }

    public string MaCuonSach { get; set; } = null!;

    public DateOnly? NgayMuon { get; set; }

    public int? SoNgayTre { get; set; }

    public virtual Cuonsach MaCuonSachNavigation { get; set; } = null!;
}
