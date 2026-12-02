using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BookStore.Models;
using BookStore.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;

namespace BookStore.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly AppDbContext _context;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, AppDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        private async Task<string> TaoMaVi()
        {
            const string kyTu = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            string maVi;

            do
            {
                maVi = new string(Enumerable.Range(0, 5).Select(_ => kyTu[RandomNumberGenerator.GetInt32(kyTu.Length)]).ToArray());

            } while (await _context.ViTiens.AnyAsync(v => v.MaVi == maVi));

            return maVi;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            var viTien = new ViTien
            {
                MaVi = await TaoMaVi(),
                UserId = user.Id,
                SoDu = 0
            };

            _context.ViTiens.Add(viTien);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty,
                    "Tên đăng nhập hoặc mật khẩu không chính xác.");

                return View(model);
            }

            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                model.Password,
                lockoutOnFailure: true
            );

            if (!result.Succeeded)
            {
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Tài khoản đã bị khóa do đăng nhập sai quá nhiều lần.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không chính xác.");
                }

                return View(model);
            }

            string requiredRole = model.IsAdminLogin ? "Admin" : "Customer";

            bool hasRole = await _userManager.IsInRoleAsync(user, requiredRole);

            if (!hasRole)
            {
                ModelState.AddModelError(string.Empty, "Tài khoản không có quyền đăng nhập theo lựa chọn này.");

                return View(model);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Details()
        {
            var userId = _userManager.GetUserId(User);

            var user = await _context.Users.Include(u => u.ViTien).FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            var model = new EditAccountViewModel
            {
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                DiaChiNhanHang = user.DiaChiNhanHang
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditAccountViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.DiaChiNhanHang = model.DiaChiNhanHang;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Cập nhật thông tin tài khoản thành công!";
                return RedirectToAction(nameof(Details));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize(Roles = "Customer")]
        [HttpGet]
        public IActionResult NapTien()
        {
            return View();
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NapTien(NapTienViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);

            var viTien = await _context.ViTiens.FirstOrDefaultAsync(v => v.UserId == userId);

            if (viTien == null)
            {
                return NotFound();
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            decimal soDuTruoc = viTien.SoDu;

            viTien.SoDu += model.SoTien;

            var giaoDich = new GiaoDichVi
            {
                MaGiaoDichCode = await TaoMaGiaoDich(),

                MaVi = viTien.MaVi,
                LoaiGiaoDich = "NapTien",
                SoTien = model.SoTien,
                SoDuTruoc = soDuTruoc,
                SoDuSau = viTien.SoDu,
                MoTa = "Nạp tiền vào ví (mô phỏng)",
                NgayGiaoDich = DateTime.UtcNow
            };

            _context.GiaoDichVis.Add(giaoDich);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            TempData["SuccessMessage"] = "Nạp tiền thành công!";

            return RedirectToAction(nameof(Details));
        }

        private async Task<string> TaoMaGiaoDich()
        {
            const string kyTu = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            string maGiaoDich;

            do
            {
                maGiaoDich = new string(Enumerable.Range(0, 9).Select(_ => kyTu[ RandomNumberGenerator.GetInt32(kyTu.Length)]).ToArray());

            } while (await _context.GiaoDichVis.AnyAsync(gd => gd.MaGiaoDichCode == maGiaoDich));

            return maGiaoDich;
        }

        [Authorize(Roles = "Customer")]
        [HttpGet]
        public async Task<IActionResult> LichSuGiaoDich()
        {
            var userId = _userManager.GetUserId(User);

            var viTien = await _context.ViTiens.FirstOrDefaultAsync(v => v.UserId == userId);

            if (viTien == null)
            {
                return NotFound();
            }

            var danhSachGiaoDich = await _context.GiaoDichVis.Where(gd => gd.MaVi == viTien.MaVi).OrderByDescending(gd => gd.NgayGiaoDich).ToListAsync();

            return View(danhSachGiaoDich);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> QuanLyGiaoDich(
            string? tenTaiKhoan,
            string? loaiGiaoDich,
            DateTime? tuNgay,
            DateTime? denNgay)
        {
            var query = _context.GiaoDichVis.Include(gd => gd.ViTien).ThenInclude(v => v!.User).AsQueryable();

            if (!string.IsNullOrWhiteSpace(tenTaiKhoan))
            {
                query = query.Where(gd => gd.ViTien!.User!.UserName!.Contains(tenTaiKhoan.Trim()));
            }

            if (!string.IsNullOrWhiteSpace(loaiGiaoDich))
            {
                query = query.Where(gd => gd.LoaiGiaoDich == loaiGiaoDich);
            }

            if (tuNgay.HasValue)
            {
                query = query.Where(gd => gd.NgayGiaoDich >= tuNgay.Value);
            }

            if (denNgay.HasValue)
            {
                var ngayKetThuc = denNgay.Value.Date.AddDays(1);

                query = query.Where(gd => gd.NgayGiaoDich < ngayKetThuc);
            }

            var danhSachGiaoDich = await query.OrderByDescending(gd => gd.NgayGiaoDich).ToListAsync();

            return View(danhSachGiaoDich);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ChiTietDonHang(int id)
        {
            var donHang = await _context.DonHangs.Include(dh => dh.User).Include(dh => dh.ChiTietDonHangs).FirstOrDefaultAsync(dh => dh.MaDonHang == id);

            if (donHang == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Customer"))
            {
                var userId = _userManager.GetUserId(User);

                if (donHang.UserId != userId)
                {
                    return Forbid();
                }
            }
            else if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return View(donHang);
        }

    }

}