using Shop_HieuBStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Shop_HieuBStore.Data
{
    public class Shop_HieuBStoreContext : DbContext
    {
        public Shop_HieuBStoreContext(DbContextOptions<Shop_HieuBStoreContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> LOAISPs { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<KHACHHANG> KhachHangs { get; set; }
        public DbSet<GioHang> GioHang { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChitietHoadon> ChiTietHoaDon { get; set; }
        public DbSet<BaiViet> BaiViet { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Khóa chính kép cho bảng ChiTietHoaDon
            modelBuilder.Entity<ChitietHoadon>()
                .HasKey(c => new { c.MaHD, c.MaSP });

            modelBuilder.Entity<ChitietHoadon>()
                .HasOne(c => c.HoaDon)
                .WithMany(h => h.ChiTietHoaDon)
                .HasForeignKey(c => c.MaHD)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChitietHoadon>()
                .HasOne(c => c.SanPham)
                .WithMany(p => p.ChiTietHoaDon)
                .HasForeignKey(c => c.MaSP)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
