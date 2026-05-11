using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Tacgia
{
    public string MaTacGia { get; set; } = null!;

    public string? TenTacGia { get; set; }

    public virtual ICollection<Tuasach> MaTuaSaches { get; set; } = new List<Tuasach>();
}
