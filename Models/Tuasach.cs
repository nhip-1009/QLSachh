using System;
using System.Collections.Generic;

namespace QLSachh.Models;

public partial class Tuasach
{
    public string MaTuaSach { get; set; } = null!;

    public string? TenTuaSach { get; set; }

    public string? MaTheLoai { get; set; }

    public virtual Theloai? MaTheLoaiNavigation { get; set; }

    public virtual ICollection<Sach> Saches { get; set; } = new List<Sach>();

    public virtual ICollection<Tacgia> MaTacGia { get; set; } = new List<Tacgia>();
}
