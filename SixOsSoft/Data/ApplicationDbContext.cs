using Microsoft.EntityFrameworkCore;
using SixOsSoft.Models;

namespace SixOsSoft.Data
{
    /// <summary>
    /// Entity Framework Core DbContext cho hệ thống website Phòng Khám Đa Khoa MINDLAB BẾN TRE.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TrangChu> TrangChus => Set<TrangChu>();
        public DbSet<GioiThieu> GioiThieus => Set<GioiThieu>();
        public DbSet<ChuyenKhoa> ChuyenKhoas => Set<ChuyenKhoa>();
        public DbSet<DichVu> DichVus => Set<DichVu>();
        public DbSet<BacSi> BacSis => Set<BacSi>();
        public DbSet<TinTuc> TinTucs => Set<TinTuc>();
        public DbSet<LienHe> LienHes => Set<LienHe>();
        public DbSet<DangKyBanTin> DangKyBanTins => Set<DangKyBanTin>();
        public DbSet<TaiKhoanAdmin> TaiKhoanAdmins => Set<TaiKhoanAdmin>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TinTuc>()
                .HasIndex(t => t.Slug)
                .IsUnique();

            modelBuilder.Entity<DangKyBanTin>()
                .HasIndex(d => d.Email)
                .IsUnique();

            modelBuilder.Entity<TaiKhoanAdmin>()
                .HasIndex(a => a.TenDangNhap)
                .IsUnique();
        }
    }
}
