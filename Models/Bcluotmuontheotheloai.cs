using System.ComponentModel.DataAnnotations;

namespace QLSachh.Models
{
    public partial class Bcluotmuontheotheloai
    {
        [Key] // Thêm thẻ này để chắc chắn EF nhận diện được khóa chính
        public string MaBaoCao { get; set; } = null!;
        public int? Thang { get; set; }
        public int? Nam { get; set; }
        public int? TongSoLuotMuon { get; set; }
    }
}