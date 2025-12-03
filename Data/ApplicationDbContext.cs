using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NGHIENCUUKHOAHOC.Models;

namespace NGHIENCUUKHOAHOC.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ================================
        // KHAI BÁO DBSET TIẾNG VIỆT
        // ================================

        // 1. Cán bộ – giảng viên
        public DbSet<CanBo> CanBo { get; set; }

        // 2. Giáo trình – tài liệu biên soạn
        public DbSet<GiaoTrinh> GiaoTrinh { get; set; }

        // 3. Công bố khoa học
        public DbSet<CongBo> CongBo { get; set; }

        // 4. Văn bằng – sáng chế
        public DbSet<SangChe> SangChe { get; set; }

        // 5. Đóng góp tác giả
        public DbSet<DongGopTacGia> DongGopTacGia { get; set; }

        // 6. Tiến độ biên soạn giáo trình
        public DbSet<TienDoBienSoan> TienDoBienSoan { get; set; }

        // ================================
        // CẤU HÌNH QUAN HỆ (TỪ BƯỚC 3)
        // ================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cán bộ -> nhiều đóng góp tác giả
            modelBuilder.Entity<DongGopTacGia>()
                .HasOne(d => d.CanBo)
                .WithMany(c => c.DanhSachDongGop)
                .HasForeignKey(d => d.CanBoId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Giáo trình -> nhiều đóng góp tác giả
            modelBuilder.Entity<DongGopTacGia>()
                .HasOne(d => d.GiaoTrinh)
                .WithMany(g => g.DanhSachTacGia)
                .HasForeignKey(d => d.GiaoTrinhId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. Công bố -> nhiều đóng góp tác giả
            modelBuilder.Entity<DongGopTacGia>()
                .HasOne(d => d.CongBo)
                .WithMany(p => p.DanhSachTacGia)
                .HasForeignKey(d => d.CongBoId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. Sáng chế -> nhiều đóng góp tác giả
            modelBuilder.Entity<DongGopTacGia>()
                .HasOne(d => d.SangChe)
                .WithMany(s => s.DanhSachTacGia)
                .HasForeignKey(d => d.SangCheId)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. Giáo trình -> nhiều tiến độ biên soạn
            modelBuilder.Entity<TienDoBienSoan>()
                .HasOne(t => t.GiaoTrinh)
                .WithMany(g => g.TienDoBienSoan)
                .HasForeignKey(t => t.GiaoTrinhId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
