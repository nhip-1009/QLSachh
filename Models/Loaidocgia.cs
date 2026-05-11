using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Loaidocgia
{
    public string MaLoaiDocGia { get; set; } = null!;

    public string? TenLoaiDocGia { get; set; }

    public virtual ICollection<Docgia> Docgia { get; set; } = new List<Docgia>();
}
