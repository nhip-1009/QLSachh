using Microsoft.EntityFrameworkCore;

namespace QLSachh.Models
{
    public partial class QLThuVienContext : DbContext
    {
        public QLThuVienContext() { }

        public QLThuVienContext(DbContextOptions<QLThuVienContext> options)
            : base(options) { }

        // =================================================================================
        // 1. DANH SÁCH DBSET (ĐÃ BỎ PHANQUYEN & CT_TACGIA THEO Ý MÀY)
        // =================================================================================
        public virtual DbSet<Nguoidung> Nguoidungs { get; set; }
        public virtual DbSet<Nhomnguoidung> Nhomnguoidungs { get; set; }
        public virtual DbSet<Chucnang> Chucnangs { get; set; }
        public virtual DbSet<Docgia> Docgia { get; set; }
        public virtual DbSet<Loaidocgia> Loaidocgia { get; set; }
        public virtual DbSet<Phieuthu> Phieuthus { get; set; }
        public virtual DbSet<Sach> Saches { get; set; }
        public virtual DbSet<Theloai> Theloais { get; set; }
        public virtual DbSet<Tacgia> Tacgia { get; set; }
        public virtual DbSet<Tuasach> Tuasaches { get; set; }
        public virtual DbSet<Cuonsach> Cuonsaches { get; set; }
        public virtual DbSet<Phieunhapsach> Phieunhapsaches { get; set; }
        public virtual DbSet<CtPhieunhap> CtPhieunhaps { get; set; }
        public virtual DbSet<Phieumuontra> Phieumuontras { get; set; }
        public virtual DbSet<Thamso> Thamsos { get; set; }
        public virtual DbSet<Bcluotmuontheotheloai> Bcluotmuontheotheloais { get; set; }
        public virtual DbSet<CtBcluotmuontheotheloai> CtBcluotmuontheotheloais { get; set; }
        public virtual DbSet<BcSachtratre> BcSachtratres { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // =================================================================================
            // 2. ÁNH XẠ BẢNG & KHÓA CHÍNH (HasKey)
            // =================================================================================
            modelBuilder.Entity<Nguoidung>().ToTable("NGUOIDUNG").HasKey(e => e.MaNguoiDung);
            modelBuilder.Entity<Nhomnguoidung>().ToTable("NHOMNGUOIDUNG").HasKey(e => e.MaNhomNguoiDung);
            modelBuilder.Entity<Chucnang>().ToTable("CHUCNANG").HasKey(e => e.MaChucNang);
            modelBuilder.Entity<Docgia>().ToTable("DOCGIA").HasKey(e => e.MaDocGia);
            modelBuilder.Entity<Loaidocgia>().ToTable("LOAIDOCGIA").HasKey(e => e.MaLoaiDocGia);
            modelBuilder.Entity<Phieuthu>().ToTable("PHIEUTHU").HasKey(e => e.SoPhieuThu);
            modelBuilder.Entity<Sach>().ToTable("SACH").HasKey(e => e.MaSach);
            modelBuilder.Entity<Theloai>().ToTable("THELOAI").HasKey(e => e.MaTheLoai);
            modelBuilder.Entity<Tacgia>().ToTable("TACGIA").HasKey(e => e.MaTacGia);
            modelBuilder.Entity<Tuasach>().ToTable("TUASACH").HasKey(e => e.MaTuaSach);
            modelBuilder.Entity<Cuonsach>().ToTable("CUONSACH").HasKey(e => e.MaCuonSach);
            modelBuilder.Entity<Phieunhapsach>().ToTable("PHIEUNHAPSACH").HasKey(e => e.SoPhieuNhap);
            modelBuilder.Entity<CtPhieunhap>().ToTable("CT_PHIEUNHAP").HasKey(e => new { e.SoPhieuNhap, e.MaSach });
            modelBuilder.Entity<Phieumuontra>().ToTable("PHIEUMUONTRA").HasKey(e => e.SoPhieuMuonTra);
            modelBuilder.Entity<Thamso>().ToTable("THAMSO").HasKey(e => e.Id);
            modelBuilder.Entity<Bcluotmuontheotheloai>().ToTable("BCLUOTMUONTHEOTHELOAI").HasKey(e => e.MaBaoCao);
            modelBuilder.Entity<CtBcluotmuontheotheloai>().ToTable("CT_BCLUOTMUONTHEOTHELOAI").HasKey(e => new { e.MaBaoCao, e.MaTheLoai });
            modelBuilder.Entity<BcSachtratre>().ToTable("BC_SACHTRATRE").HasKey(e => new { e.Ngay, e.MaCuonSach });

            // =================================================================================
            // 3. ĐẶC TRỊ LỖI NGOẠI KHÓA (Navigation)
            // =================================================================================

            // Cho Phiếu Mượn Trả
            modelBuilder.Entity<Phieumuontra>()
                .HasOne(d => d.MaDocGiaNavigation)
                .WithMany(p => p.Phieumuontras)
                .HasForeignKey(d => d.MaDocGia)
                .HasConstraintName("FK_PMT_DOCGIA");

            modelBuilder.Entity<Phieumuontra>()
                .HasOne(d => d.MaCuonSachNavigation)
                .WithMany(p => p.Phieumuontras)
                .HasForeignKey(d => d.MaCuonSach)
                .HasConstraintName("FK_PMT_CUONSACH");

            // Cho Độc giả
            modelBuilder.Entity<Docgia>()
                .HasOne(d => d.MaLoaiDocGiaNavigation)
                .WithMany(p => p.Docgia)
                .HasForeignKey(d => d.MaLoaiDocGia)
                .HasConstraintName("FK_DOCGIA_LOAIDOCGIA");

            // Cho Người dùng
            modelBuilder.Entity<Nguoidung>()
                .HasOne(d => d.MaNhomNavigation)
                .WithMany(p => p.Nguoidungs)
                .HasForeignKey(d => d.MaNhom)
                .HasConstraintName("FK_NGUOIDUNG_NHOM");

            base.OnModelCreating(modelBuilder);
        }
    }
}