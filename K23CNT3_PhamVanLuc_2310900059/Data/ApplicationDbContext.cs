using Microsoft.EntityFrameworkCore;
using K23CNT3_PhamVanLuc_2310900059.Models;

namespace K23CNT3_PhamVanLuc_2310900059.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet cho tất cả các bảng
        public DbSet<SanPham> SanPham { get; set; }
        public DbSet<Loai> Loai { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<CTHoaDon> CTHoaDon { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }
        public DbSet<NhomNguoiDung> NhomNguoiDung { get; set; }
        public DbSet<PhieuNhap> PhieuNhap { get; set; }
        public DbSet<CTPhieuNhap> CTPhieuNhap { get; set; }
        public DbSet<ManHinh> ManHinh { get; set; }
        public DbSet<Quyen> Quyen { get; set; }
        public DbSet<TinTuc> TinTuc { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình khóa chính cho tất cả các bảng
            modelBuilder.Entity<SanPham>().HasKey(sp => sp.MaSP);
            modelBuilder.Entity<Loai>().HasKey(l => l.MaLoai);
            modelBuilder.Entity<KhachHang>().HasKey(kh => kh.MaKH);
            modelBuilder.Entity<NhanVien>().HasKey(nv => nv.MaNV);
            modelBuilder.Entity<HoaDon>().HasKey(hd => hd.MaHD);
            modelBuilder.Entity<CTHoaDon>().HasKey(ct => ct.MaCT);
            modelBuilder.Entity<NhaCungCap>().HasKey(ncc => ncc.MaNCC);
            modelBuilder.Entity<NhomNguoiDung>().HasKey(n => n.MaNhom);
            modelBuilder.Entity<PhieuNhap>().HasKey(pn => pn.MaPN);
            modelBuilder.Entity<CTPhieuNhap>().HasKey(ct => ct.MaCT);
            modelBuilder.Entity<ManHinh>().HasKey(mh => mh.MaMH);
            modelBuilder.Entity<Quyen>().HasKey(q => q.MaQuyen);
            modelBuilder.Entity<TinTuc>().HasKey(t => t.MaTinTuc);

            // Cấu hình Identity columns
            modelBuilder.Entity<Loai>()
                .Property(l => l.MaLoai)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<CTHoaDon>()
                .Property(ct => ct.MaCT)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<NhaCungCap>()
                .Property(ncc => ncc.MaNCC)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<ManHinh>()
                .Property(mh => mh.MaMH)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Quyen>()
                .Property(q => q.MaQuyen)
                .ValueGeneratedOnAdd();
            modelBuilder.Entity<TinTuc>() 
                .Property(t => t.MaTinTuc)
                .ValueGeneratedOnAdd();


            // Cấu hình precision cho các trường decimal
            modelBuilder.Entity<TinTuc>(entity =>
            {
                entity.Property(t => t.TieuDe)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(t => t.TomTat)
                    .HasMaxLength(500);

                entity.Property(t => t.NoiDung)
                    .IsRequired();

                entity.Property(t => t.HinhAnh)
                    .HasMaxLength(255)
                    .HasDefaultValue("default-news.jpg");

                entity.Property(t => t.TacGia)
                    .HasMaxLength(100)
                    .HasDefaultValue("Administrator");

                entity.Property(t => t.LuotXem)
                    .HasDefaultValue(0);

                entity.Property(t => t.TrangThai)
                    .HasDefaultValue(true);

                entity.Property(t => t.NgayDang)
                    .HasDefaultValueSql("GETDATE()");
            });
            modelBuilder.Entity<HoaDon>()
                .Property(hd => hd.TongTien)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PhieuNhap>()
                .Property(pn => pn.TongTien)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.DonGia)
                .HasPrecision(18, 2);

            // Cấu hình độ dài cho các trường string
            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.MaSP)
                .HasMaxLength(10);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.TenSP)
                .HasMaxLength(255);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.KichThuoc)
                .HasMaxLength(50);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.MauSac)
                .HasMaxLength(50);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.ChatLieu)
                .HasMaxLength(50);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.XuatXu)
                .HasMaxLength(50);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.DonVi)
                .HasMaxLength(20);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.ChuongTrinhApDung)
                .HasMaxLength(255);

            modelBuilder.Entity<KhachHang>()
                .Property(kh => kh.MaKH)
                .HasMaxLength(10);

            modelBuilder.Entity<KhachHang>()
                .Property(kh => kh.HoTen)
                .HasMaxLength(255);

            modelBuilder.Entity<KhachHang>()
                .Property(kh => kh.DienThoai)
                .HasMaxLength(11);

            modelBuilder.Entity<KhachHang>()
                .Property(kh => kh.MaNhom)
                .HasMaxLength(6);

            modelBuilder.Entity<KhachHang>()
                .Property(kh => kh.TinhTrang)
                .HasMaxLength(10);

            modelBuilder.Entity<NhanVien>()
                .Property(nv => nv.MaNV)
                .HasMaxLength(10);

            modelBuilder.Entity<NhanVien>()
                .Property(nv => nv.TenNV)
                .HasMaxLength(255);

            modelBuilder.Entity<NhanVien>()
                .Property(nv => nv.CCCD)
                .HasMaxLength(13);

            modelBuilder.Entity<NhanVien>()
                .Property(nv => nv.DienThoai)
                .HasMaxLength(11);

            modelBuilder.Entity<NhanVien>()
                .Property(nv => nv.MaNhom)
                .HasMaxLength(6);

            modelBuilder.Entity<NhanVien>()
                .Property(nv => nv.TinhTrang)
                .HasMaxLength(10);

            modelBuilder.Entity<HoaDon>()
                .Property(hd => hd.MaHD)
                .HasMaxLength(10);

            modelBuilder.Entity<HoaDon>()
                .Property(hd => hd.MaKH)
                .HasMaxLength(10);

            modelBuilder.Entity<HoaDon>()
                .Property(hd => hd.MaNV)
                .HasMaxLength(10);

            modelBuilder.Entity<CTHoaDon>()
                .Property(ct => ct.MaHD)
                .HasMaxLength(10);

            modelBuilder.Entity<CTHoaDon>()
                .Property(ct => ct.MaSP)
                .HasMaxLength(10);

            modelBuilder.Entity<NhomNguoiDung>()
                .Property(n => n.MaNhom)
                .HasMaxLength(6);

            modelBuilder.Entity<NhomNguoiDung>()
                .Property(n => n.TenNhom)
                .HasMaxLength(255);

            modelBuilder.Entity<PhieuNhap>()
                .Property(pn => pn.MaPN)
                .HasMaxLength(10);

            modelBuilder.Entity<PhieuNhap>()
                .Property(pn => pn.MaNV)
                .HasMaxLength(10);

            modelBuilder.Entity<CTPhieuNhap>()
                .Property(ct => ct.MaCT)
                .HasMaxLength(10);

            modelBuilder.Entity<CTPhieuNhap>()
                .Property(ct => ct.MaPN)
                .HasMaxLength(10);

            modelBuilder.Entity<CTPhieuNhap>()
                .Property(ct => ct.MaSP)
                .HasMaxLength(10);

            modelBuilder.Entity<ManHinh>()
                .Property(mh => mh.TenMH)
                .HasMaxLength(15);

            // Cấu hình mối quan hệ - ĐƠN GIẢN HÓA để tránh lỗi
            modelBuilder.Entity<SanPham>()
                .HasOne(sp => sp.Loai)
                .WithMany(l => l.SanPhams)
                .HasForeignKey(sp => sp.MaLoai);

            modelBuilder.Entity<SanPham>()
                .HasOne(sp => sp.NhaCungCap)
                .WithMany(ncc => ncc.SanPhams)
                .HasForeignKey(sp => sp.MaNCC);

            modelBuilder.Entity<KhachHang>()
                .HasOne(kh => kh.NhomNguoiDung)
                .WithMany(n => n.KhachHangs)
                .HasForeignKey(kh => kh.MaNhom);

            modelBuilder.Entity<NhanVien>()
                .HasOne(nv => nv.NhomNguoiDung)
                .WithMany(n => n.NhanViens)
                .HasForeignKey(nv => nv.MaNhom);

            modelBuilder.Entity<HoaDon>()
                .HasOne(hd => hd.KhachHang)
                .WithMany(kh => kh.HoaDons)
                .HasForeignKey(hd => hd.MaKH);

            modelBuilder.Entity<HoaDon>()
                .HasOne(hd => hd.NhanVien)
                .WithMany(nv => nv.HoaDons)
                .HasForeignKey(hd => hd.MaNV);

            modelBuilder.Entity<CTHoaDon>()
                .HasOne(ct => ct.HoaDon)
                .WithMany(hd => hd.CTHoaDons)
                .HasForeignKey(ct => ct.MaHD);

            modelBuilder.Entity<CTHoaDon>()
                .HasOne(ct => ct.SanPham)
                .WithMany()
                .HasForeignKey(ct => ct.MaSP);

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(pn => pn.NhanVien)
                .WithMany(nv => nv.PhieuNhaps)
                .HasForeignKey(pn => pn.MaNV);

            modelBuilder.Entity<CTPhieuNhap>()
                .HasOne(ct => ct.PhieuNhap)
                .WithMany(pn => pn.CTPhieuNhaps)
                .HasForeignKey(ct => ct.MaPN);

            modelBuilder.Entity<CTPhieuNhap>()
                .HasOne(ct => ct.SanPham)
                .WithMany()
                .HasForeignKey(ct => ct.MaSP);

            modelBuilder.Entity<Quyen>()
                .HasOne(q => q.ManHinh)
                .WithMany(mh => mh.Quyens)
                .HasForeignKey(q => q.MaMH);

            modelBuilder.Entity<Quyen>()
                .HasOne(q => q.NhomNguoiDung)
                .WithMany(n => n.Quyens)
                .HasForeignKey(q => q.MaNhom);

            // Cấu hình giá trị mặc định
            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.TinhTrang)
                .HasDefaultValue(true);

            modelBuilder.Entity<SanPham>()
                .Property(sp => sp.SoLuongTon)
                .HasDefaultValue(0);

            modelBuilder.Entity<HoaDon>()
                .Property(hd => hd.TinhTrang)
                .HasDefaultValue(true);

            modelBuilder.Entity<HoaDon>()
                .Property(hd => hd.NgayLap)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<PhieuNhap>()
                .Property(pn => pn.NgayLap)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}