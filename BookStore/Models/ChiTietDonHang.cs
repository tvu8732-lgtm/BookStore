
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class ChiTietDonHang
    {
        [Key]
        public int MaChiTietDonHang { get; set; }

        public int MaDonHang { get; set; }

        [ForeignKey(nameof(MaDonHang))]
        public DonHang? DonHang { get; set; }

        public int MaSach { get; set; }

        [ForeignKey(nameof(MaSach))]
        public Sach? Sach { get; set; }

        [Required]
        [StringLength(150)]
        public string TenSach { get; set; } = "";

        [Column(TypeName = "numeric(18,2)")]
        public decimal DonGia { get; set; }

        public int SoLuong { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal ThanhTien { get; set; }
    }
}
