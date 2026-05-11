using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Phieumuontra
{
    public string SoPhieuMuonTra { get; set; } = null!;

    public string? MaDocGia { get; set; }

    public string? MaCuonSach { get; set; }

    public DateOnly? NgayMuon { get; set; }

    public DateOnly? HanTra { get; set; }

    public DateOnly? NgayTra { get; set; }

    public decimal? SoTienPhat { get; set; }

    public virtual Cuonsach? MaCuonSachNavigation { get; set; }

    public virtual Docgia? MaDocGiaNavigation { get; set; }
}
