
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class DonHang
    {
        [Key]
        public int MaDonHang { get; set; }

        [Required]
        [StringLength(32)]
        public string MaXacNhan { get; set; } = "";

        [Required]
        public string UserId { get; set; } = "";

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [Required]
        [StringLength(256)]
        public string TenNguoiNhan { get; set; } = "";

        [Required]
        [StringLength(255)]
        public string DiaChiNhanHang { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string SoDienThoai { get; set; } = "";

        public DateTime NgayDat { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "numeric(18,2)")]
        public decimal TongTien { get; set; }

        [Required]
        [StringLength(30)]
        public string TrangThai { get; set; } = "Giao Dịch Thành Công";

        public ICollection<ChiTietDonHang> ChiTietDonHangs {get; set; } = new List<ChiTietDonHang>();

        public ICollection<GiaoDichVi> GiaoDichVis { get; set; } = new List<GiaoDichVi>();
    }
}

