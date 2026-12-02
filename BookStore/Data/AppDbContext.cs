
using BookStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Sach> Sachs { get; set; }
        public DbSet<TheLoai> TheLoais { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<ViTien> ViTiens { get; set; }
        public DbSet<GiaoDichVi> GiaoDichVis { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Cart)
                .WithOne(c => c.User)
                .HasForeignKey<Cart>(c => c.UserId);

            builder.Entity<ApplicationUser>()
                .HasOne(u => u.ViTien)
                .WithOne(v => v.User)
                .HasForeignKey<ViTien>(v => v.UserId);

            builder.Entity<ViTien>()
                .HasIndex(v => v.UserId)
                .IsUnique();

            builder.Entity<ViTien>()
                .HasMany(v => v.GiaoDichVis)
                .WithOne(gd => gd.ViTien)
                .HasForeignKey(gd => gd.MaVi);

            builder.Entity<GiaoDichVi>()
                .HasIndex(gd => gd.MaGiaoDichCode)
                .IsUnique();

            builder.Entity<Cart>()
                .HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.MaGioHang);

            builder.Entity<Sach>()
                .HasMany<CartItem>()
                .WithOne(ci => ci.Sach)
                .HasForeignKey(ci => ci.MaSach);

            builder.Entity<CartItem>()
                .HasIndex(ci => new { ci.MaGioHang, ci.MaSach })
                .IsUnique();

            builder.Entity<ApplicationUser>()
                .HasMany<DonHang>()
                .WithOne(dh => dh.User)
                .HasForeignKey(dh => dh.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DonHang>()
                .HasMany(dh => dh.ChiTietDonHangs)
                .WithOne(ct => ct.DonHang)
                .HasForeignKey(ct => ct.MaDonHang);

            builder.Entity<DonHang>()
                .HasMany(dh => dh.GiaoDichVis)
                .WithOne(gd => gd.DonHang)
                .HasForeignKey(gd => gd.MaDonHang)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DonHang>()
                .HasIndex(dh => dh.MaXacNhan)
                .IsUnique();

            builder.Entity<Sach>()
                .HasMany<ChiTietDonHang>()
                .WithOne(ct => ct.Sach)
                .HasForeignKey(ct => ct.MaSach)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}