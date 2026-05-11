using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Theloai
{
    public string MaTheLoai { get; set; } = null!;

    public string? TenTheLoai { get; set; }

    public virtual ICollection<CtBcluotmuontheotheloai> CtBcluotmuontheotheloais { get; set; } = new List<CtBcluotmuontheotheloai>();

    public virtual ICollection<Tuasach> Tuasaches { get; set; } = new List<Tuasach>();
}
