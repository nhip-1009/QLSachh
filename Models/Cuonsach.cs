using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Cuonsach
{
    public string MaCuonSach { get; set; } = null!;

    public int? MaSach { get; set; }

    public bool? TinhTrang { get; set; }

    public virtual ICollection<BcSachtratre> BcSachtratres { get; set; } = new List<BcSachtratre>();

    public virtual Sach? MaSachNavigation { get; set; }

    public virtual ICollection<Phieumuontra> Phieumuontras { get; set; } = new List<Phieumuontra>();
}
