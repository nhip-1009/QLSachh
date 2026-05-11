using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Thamso
{
    public int Id { get; set; }

    public int? TuoiToiDa { get; set; }

    public int? TuoiToiThieu { get; set; }

    public int? ThoiHanThe { get; set; }

    public int? ThoiHanNhanSach { get; set; }

    public int? SoSachMuonToiDa { get; set; }

    public int? SoNgayMuonToiDa { get; set; }

    public decimal? DonGiaPhat { get; set; }

    public bool? AdQdkiemTraSoTienThu { get; set; }
}
