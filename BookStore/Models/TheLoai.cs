using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class TheLoai
    {
        [Key]
        public int MaTheLoai { get; set; }

        [Required(ErrorMessage = "Tên thể loại không được để trống!")]
        [StringLength(100, MinimumLength = 2)]
        public string TenTheLoai { get; set; } = "";

        [StringLength(1000)]
        public string? MoTa { get; set; }

        public ICollection<Sach> Sachs { get; set; } = new List<Sach>();
    }
}