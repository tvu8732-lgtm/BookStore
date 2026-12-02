
using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class NapTienViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập số tiền muốn nạp")]
        [Range(typeof(decimal), "10000", "100000000", ErrorMessage = "Số tiền nạp phải từ 10.000đ đến 100.000.000đ")]
        public decimal SoTien { get; set; }
    }
}
