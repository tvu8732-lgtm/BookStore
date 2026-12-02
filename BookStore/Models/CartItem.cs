
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class CartItem
    {
        [Key]
        public int MaCartItem { get; set; }

        [Required]
        public int MaGioHang { get; set; }

        [ForeignKey(nameof(MaGioHang))]
        public Cart? Cart { get; set; }

        [Required]
        public int MaSach { get; set; }

        [ForeignKey(nameof(MaSach))]
        public Sach? Sach { get; set; }

        [Range(1, 1000)]
        public int SoLuong { get; set; }
    }
}
