using System.ComponentModel.DataAnnotations; // Phải có dòng này

namespace QLSachh.Models
{
    public partial class Chucnang
    {
        [Key] // Thêm dòng này để EF biết đây là Khóa chính
        public string MaChucNang { get; set; } = null!;

        public string? TenChucNang { get; set; }
        public string? TenManHinh { get; set; }
    }
}