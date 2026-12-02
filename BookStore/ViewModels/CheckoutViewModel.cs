using System.ComponentModel.DataAnnotations;

namespace BookStore.ViewModels
{
    public class CheckoutViewModel
    {
        public string MaXacNhan { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
        [StringLength(256)]
        public string TenNguoiNhan { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận hàng")]
        [StringLength(255)]
        public string DiaChiNhanHang { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20)]
        public string SoDienThoai { get; set; } = "";
    }
}