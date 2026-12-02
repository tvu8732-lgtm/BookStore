using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class Sach
    {
        [Key]
        public int MaSach { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Tên sách phải từ 2 đến 150 ký tự")]
        [RegularExpression(@"^(?=.*\p{L})[\p{L}\p{M}0-9\s.,:;!?()""'\-+#&/]+$", ErrorMessage = "Tên sách phải có ít nhất một chữ cái và không chứa ký tự không hợp lệ")]
        public string TenSach { get; set; } = "";

        [Required(ErrorMessage = "Tên tác giả không được để trống")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên tác giả phải từ 2 đến 100 ký tự")]
        [RegularExpression(@"^(?=.*\p{L})[\p{L}\p{M}]+\.?(?:[ .'-][\p{L}\p{M}]+\.?)*$", ErrorMessage = "Tên tác giả không được chứa ký tự không hợp lệ")]
        public string TacGia { get; set; } = "";

        [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Giá phải lớn hơn hoặc bằng 0 và không được vượt quá 1.000.000.000VND")]
        public decimal Gia { get; set; }
        [Range( 0, 1000000, ErrorMessage = "Số lượng không được âm và không vượt quá 1.000.000")]
        public int SoLuong { get; set; }
        public int MaTheLoai { get; set; }

        [ForeignKey(nameof(MaTheLoai))]
        public TheLoai? TheLoai { get; set; }

        [StringLength(2000)]
        public string? MoTa { get; set; }

        [StringLength(500)]
        public string? AnhBia { get; set; }
    }
}
