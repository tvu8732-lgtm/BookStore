using System.ComponentModel.DataAnnotations;

namespace BookStore.ViewModels
{
    public class CheckoutConfirmViewModel
    {
        public string MaXacNhan { get; set; } = "";
        public string TenTaiKhoan { get; set; } = "";

        public decimal SoDuHienTai { get; set; }

        public decimal SoDuSauThanhToan { get; set; }

        public string TenNguoiNhan { get; set; } = "";

        public string DiaChiNhanHang { get; set; } = "";

        public string SoDienThoai { get; set; } = "";

        public List<CheckoutItemViewModel> DanhSachSach { get; set; } = new List<CheckoutItemViewModel>();

        public decimal TongTien { get; set; }
    }

    public class CheckoutItemViewModel
    {
        public string TenSach { get; set; } = "";

        public string? AnhBia { get; set; }

        public decimal DonGia { get; set; }

        public int SoLuong { get; set; }

        public decimal ThanhTien { get; set; }
    }
}