using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.ViewModels;
using System.Security.Cryptography;

namespace BookStore.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int maSach, string? returnUrl)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return Challenge();

            var sach = await _context.Sachs.FirstOrDefaultAsync(s => s.MaSach == maSach);

            if (sach == null) return NotFound();

            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = user.Id
                };

                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var cartItem = await _context.CartItems.FirstOrDefaultAsync(ci => ci.MaGioHang == cart.MaGioHang && ci.MaSach == maSach);

            if (cartItem != null)
            {
                cartItem.SoLuong++;
            }
            else
            {
                cartItem = new CartItem
                {
                    MaGioHang = cart.MaGioHang,
                    MaSach = maSach,
                    SoLuong = 1
                };

                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return Challenge();

            var cart = await _context.Carts.Include(c => c.CartItems).ThenInclude(ci => ci.Sach).FirstOrDefaultAsync(c => c.UserId == user.Id);

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int maCartItem, int soLuong)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var cartItem = await _context.CartItems.Include(ci => ci.Cart).Include(ci => ci.Sach)
                .FirstOrDefaultAsync(ci => ci.MaCartItem == maCartItem && ci.Cart!.UserId == user.Id);

            if (cartItem == null) return NotFound();

            if (soLuong < 1 || soLuong > cartItem.Sach!.SoLuong)
            {
                TempData["ThongBao"] = "Số lượng không hợp lệ hoặc vượt quá tồn kho.";

                return RedirectToAction("Index");
            }

            cartItem.SoLuong = soLuong;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromCart(int maCartItem)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return Challenge();

            var cartItem = await _context.CartItems.Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.MaCartItem == maCartItem && ci.Cart!.UserId == user.Id);

            if (cartItem == null) return NotFound();

            _context.CartItems.Remove(cartItem);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return Challenge();

            var cart = await _context.Carts.Include(c => c.CartItems).ThenInclude(ci => ci.Sach).FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["ThongBao"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Index");
            }

            var donHangGanNhat = await _context.DonHangs.Where(dh => dh.UserId == user.Id).OrderByDescending(dh => dh.NgayDat).FirstOrDefaultAsync();

            var model = new CheckoutViewModel();

            if (donHangGanNhat != null)
            {
                model.TenNguoiNhan = donHangGanNhat.TenNguoiNhan;
                model.DiaChiNhanHang = donHangGanNhat.DiaChiNhanHang;
                model.SoDienThoai = donHangGanNhat.SoDienThoai;
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return Challenge();

            if (!ModelState.IsValid) return View(model);

            var cart = await _context.Carts.Include(c => c.CartItems).ThenInclude(ci => ci.Sach).FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["ThongBao"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Index");
            }

            decimal tongTien = 0;

            foreach (var item in cart.CartItems)
            {
                if (item.Sach == null || item.SoLuong < 1 || item.SoLuong > item.Sach.SoLuong)
                {
                    TempData["ThongBao"] ="Một hoặc nhiều sản phẩm không đủ số lượng trong kho. Vui lòng kiểm tra lại giỏ hàng.";

                    return RedirectToAction("Index");
                }

                tongTien += item.Sach.Gia * item.SoLuong;
            }

            var viTien = await _context.ViTiens.FirstOrDefaultAsync(v => v.UserId == user.Id);

            if (viTien == null)
            {
                TempData["ThongBao"] = "Không tìm thấy ví của tài khoản.";
                return RedirectToAction("Index");
            }

            if (viTien.SoDu < tongTien)
            {
                TempData["ThongBao"] = "Số dư ví không đủ để thanh toán đơn hàng.";

                return RedirectToAction("Index");
            }

            var confirmModel = new CheckoutConfirmViewModel
            {
                MaXacNhan = Guid.NewGuid().ToString("N"),

                TenTaiKhoan = user.UserName ?? "",
                SoDuHienTai = viTien.SoDu,
                SoDuSauThanhToan = viTien.SoDu - tongTien,

                TenNguoiNhan = model.TenNguoiNhan,
                DiaChiNhanHang = model.DiaChiNhanHang,
                SoDienThoai = model.SoDienThoai,

                TongTien = tongTien,

                DanhSachSach = cart.CartItems.Select(item =>
                    new CheckoutItemViewModel
                    {
                        TenSach = item.Sach!.TenSach,
                        AnhBia = item.Sach.AnhBia,
                        DonGia = item.Sach.Gia,
                        SoLuong = item.SoLuong,
                        ThanhTien = item.Sach.Gia * item.SoLuong
                    }).ToList()
            };

            return View("CheckoutConfirm", confirmModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmCheckout(CheckoutViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return Challenge();

            if (!ModelState.IsValid) return View("Checkout", model);

            if (string.IsNullOrWhiteSpace(model.MaXacNhan))
            {
                return BadRequest();
            }

            bool daXuLy = await _context.DonHangs.AnyAsync(dh => dh.MaXacNhan == model.MaXacNhan);

            if (daXuLy)
            {
                TempData["ThongBao"] = "Yêu cầu thanh toán này đã được xử lý trước đó.";
                return RedirectToAction("Index");
            }
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var cart = await _context.Carts.Include(c => c.CartItems).ThenInclude(ci => ci.Sach).FirstOrDefaultAsync(c => c.UserId == user.Id);

                if (cart == null || !cart.CartItems.Any())
                {
                    await transaction.RollbackAsync();

                    TempData["ThongBao"] = "Giỏ hàng của bạn đang trống.";
                    return RedirectToAction("Index");
                }

                decimal tongTien = 0;

                foreach (var item in cart.CartItems)
                {
                    if (item.Sach == null ||
                        item.SoLuong < 1 ||
                        item.SoLuong > item.Sach.SoLuong)
                    {
                        await transaction.RollbackAsync();

                        TempData["ThongBao"] = "Số lượng sách không còn hợp lệ. Vui lòng kiểm tra lại giỏ hàng.";

                        return RedirectToAction("Index");
                    }

                    tongTien += item.Sach.Gia * item.SoLuong;
                }

                var viTien = await _context.ViTiens.FirstOrDefaultAsync(v => v.UserId == user.Id);

                if (viTien == null)
                {
                    await transaction.RollbackAsync();

                    TempData["ThongBao"] = "Không tìm thấy ví Customer.";
                    return RedirectToAction("Index");
                }

                var viTienAdmin = await _context.ViTiens.FirstOrDefaultAsync(v => v.MaVi == "6Y7OZ");

                if (viTienAdmin == null)
                {
                    await transaction.RollbackAsync();

                    TempData["ThongBao"] = "Không tìm thấy ví Admin.";
                    return RedirectToAction("Index");
                }

                if (viTien.SoDu < tongTien)
                {
                    await transaction.RollbackAsync();

                    TempData["ThongBao"] = "Số dư ví không đủ để thanh toán đơn hàng.";

                    return RedirectToAction("Index");
                }

                decimal soDuTruoc = viTien.SoDu;
                decimal soDuSau = soDuTruoc - tongTien;

                decimal soDuAdminTruoc = viTienAdmin.SoDu;
                decimal soDuAdminSau = soDuAdminTruoc + tongTien;

                viTien.SoDu = soDuSau;
                viTienAdmin.SoDu = soDuAdminSau;

                var donHang = new DonHang
                {
                    UserId = user.Id,
                    TenNguoiNhan = model.TenNguoiNhan,
                    DiaChiNhanHang = model.DiaChiNhanHang,
                    SoDienThoai = model.SoDienThoai,
                    NgayDat = DateTime.UtcNow,
                    TongTien = tongTien,
                    TrangThai = "Giao Dịch Thành Công",
                    MaXacNhan = model.MaXacNhan
                };

                _context.DonHangs.Add(donHang);

                foreach (var item in cart.CartItems)
                {
                    var sach = item.Sach!;

                    var chiTiet = new ChiTietDonHang
                    {
                        DonHang = donHang,
                        MaSach = sach.MaSach,
                        TenSach = sach.TenSach,
                        DonGia = sach.Gia,
                        SoLuong = item.SoLuong,
                        ThanhTien = sach.Gia * item.SoLuong
                    };

                    _context.ChiTietDonHangs.Add(chiTiet);

                    sach.SoLuong -= item.SoLuong;
                }

                var giaoDichCustomer = new GiaoDichVi
                {
                    MaGiaoDichCode = await TaoMaGiaoDich(),
                    DonHang = donHang,
                    MaVi = viTien.MaVi,
                    LoaiGiaoDich = "ThanhToan",
                    SoTien = tongTien,
                    SoDuTruoc = soDuTruoc,
                    SoDuSau = soDuSau,
                    MoTa = "Thanh toán đơn hàng",
                    NgayGiaoDich = DateTime.UtcNow
                };

                _context.GiaoDichVis.Add(giaoDichCustomer);

                var giaoDichAdmin = new GiaoDichVi
                {
                    MaGiaoDichCode = await TaoMaGiaoDich(),
                    DonHang = donHang,
                    MaVi = viTienAdmin.MaVi,
                    LoaiGiaoDich = "NhanTien",
                    SoTien = tongTien,
                    SoDuTruoc = soDuAdminTruoc,
                    SoDuSau = soDuAdminSau,
                    MoTa = "Nhận thanh toán đơn hàng từ khách hàng",
                    NgayGiaoDich = DateTime.UtcNow
                };

                _context.GiaoDichVis.Add(giaoDichAdmin);

                _context.CartItems.RemoveRange(cart.CartItems);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["ThongBao"] = "Thanh toán thành công! Đơn hàng của bạn đã được tạo.";

                return RedirectToAction("Index");
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["ThongBao"] = "Đã xảy ra lỗi trong quá trình thanh toán. Vui lòng thử lại.";

                return RedirectToAction("Index");
            }
        }

        private async Task<string> TaoMaGiaoDich()
        {
            const string kyTu = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            string maGiaoDich;

            do
            {
                maGiaoDich = new string(Enumerable.Range(0, 9).Select(_ => kyTu[RandomNumberGenerator.GetInt32(kyTu.Length)]).ToArray()
                );

            } while (await _context.GiaoDichVis.AnyAsync(gd => gd.MaGiaoDichCode == maGiaoDich));

            return maGiaoDich;
        }
    }

}