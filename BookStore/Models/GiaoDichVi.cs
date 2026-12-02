using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class GiaoDichVi
    {
        [Key]
        public int MaGiaoDich { get; set; }

        [Required]
        [StringLength(9, MinimumLength = 9)]
        public string MaGiaoDichCode { get; set; } = "";

        [Required]
        [StringLength(5, MinimumLength = 5)]
        public string MaVi { get; set; } = "";

        [ForeignKey(nameof(MaVi))]
        public ViTien? ViTien { get; set; }

        [Required]
        [StringLength(30)]
        public string LoaiGiaoDich { get; set; } = "";

        [Column(TypeName = "numeric(18,2)")]
        public decimal SoTien { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal SoDuTruoc { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal SoDuSau { get; set; }

        [StringLength(255)]
        public string? MoTa { get; set; }

        public DateTime NgayGiaoDich { get; set; } = DateTime.UtcNow;

        public int? MaDonHang { get; set; }

        [ForeignKey(nameof(MaDonHang))]
        public DonHang? DonHang { get; set; }
    }
}