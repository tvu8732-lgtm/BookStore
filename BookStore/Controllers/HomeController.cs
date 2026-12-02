using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.RegularExpressions;
using BookStore.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace BookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public HomeController(ILogger<HomeController> logger,AppDbContext context, IWebHostEnvironment environment)
        {
            _logger = logger;
            _context = context;
            _environment = environment;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        

        private void NapDanhSachTheLoai(int? maTheLoaiDuocChon = null)
        {
            ViewBag.DanhSachTheLoai = new SelectList(_context.TheLoais.AsNoTracking().OrderBy(t => t.TenTheLoai).ToList(),
                "MaTheLoai",
                "TenTheLoai",
                maTheLoaiDuocChon
            );
        }

        public IActionResult Index(int? maTheLoai, string? tenSach, decimal? giaToiDa, int page = 1)
        {
            NapDanhSachTheLoai(maTheLoai);

            var truyVan = _context.Sachs.Include(s => s.TheLoai).AsQueryable();
            if(maTheLoai.HasValue)
            {
                var theLoaiTonTai = _context.TheLoais.Any(t => t.MaTheLoai == maTheLoai.Value);

                if (!theLoaiTonTai)
                {
                    ViewBag.ThongBaoLoi = "Thể loại không tồn tại!";
                    return View(truyVan.ToList());
                }
                truyVan = truyVan.Where(s => s.MaTheLoai == maTheLoai.Value);
            }

            if (!string.IsNullOrWhiteSpace(tenSach))
            {
                tenSach = tenSach.Trim();

                truyVan = truyVan.Where(s => EF.Functions.ILike(s.TenSach, $"%{tenSach}%"));
            }

            if (giaToiDa.HasValue)
            {
                truyVan = truyVan.Where(s => s.Gia <= giaToiDa.Value).OrderByDescending(s => s.Gia);
            }

            int pageSize = 8;

            int tongSoDauSach = truyVan.Count();

            int tongSoTrang = (int)Math.Ceiling((double)tongSoDauSach / pageSize);

            if (page < 1) page = 1;

            if (tongSoTrang > 0 && page > tongSoTrang) page = tongSoTrang;

            var danhSachSach = truyVan.OrderBy(s => s.MaSach).Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.TrangHienTai = page;
            ViewBag.TongSoTrang = tongSoTrang;

            return View(danhSachSach);
        }
        public IActionResult Details(int? maSach)
        {
            if (maSach == null)
            {
                return NotFound();
            }

            var chiTietSach = _context.Sachs.Include(s => s.TheLoai).FirstOrDefault(s => s.MaSach == maSach.Value);
            if(chiTietSach == null)
            {
                return NotFound();
            }
            return View(chiTietSach);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Add()
        {
            NapDanhSachTheLoai();
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(Sach sach, IFormFile? anhBiaFile)
        {
            if (!ModelState.IsValid)
            {
                NapDanhSachTheLoai(sach.MaTheLoai);
                return View(sach);
            }

            bool theLoaiTonTai = _context.TheLoais.Any(t => t.MaTheLoai == sach.MaTheLoai);

            if (!theLoaiTonTai)
            {
                ModelState.AddModelError(
                    "MaTheLoai",
                    "Thể loại không tồn tại!"
                );

                NapDanhSachTheLoai(sach.MaTheLoai);
                return View(sach);
            }

            sach.TenSach = sach.TenSach.Trim();

            bool daTonTai = _context.Sachs.Any(s => s.TenSach.ToLower() == sach.TenSach.ToLower());

            if (daTonTai)
            {
                ModelState.AddModelError(
                    "TenSach",
                    "Tên sách đã tồn tại trong hệ thống!"
                );

                NapDanhSachTheLoai(sach.MaTheLoai);
                return View(sach);
            }
            string phanMoRong = "";

            if (anhBiaFile != null)
            {
                if (anhBiaFile.Length == 0)
                {
                    ModelState.AddModelError(
                        "AnhBia",
                        "File ảnh không hợp lệ!"
                    );
                }
                else if (anhBiaFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "AnhBia",
                        "Ảnh không được vượt quá 5 MB!"
                    );
                }
                else
                {
                    string[] dinhDangChoPhep ={".jpg", ".jpeg", ".png", ".webp"};

                    phanMoRong = Path.GetExtension(anhBiaFile.FileName).ToLowerInvariant();

                    if (!dinhDangChoPhep.Contains(phanMoRong))
                    {
                        ModelState.AddModelError(
                            "AnhBia",
                            "Chỉ chấp nhận ảnh JPG, JPEG, PNG hoặc WebP!"
                        );
                    }
                }

                if (!ModelState.IsValid)
                {
                    NapDanhSachTheLoai(sach.MaTheLoai);
                    return View(sach);
                }

                string thuMucAnh = Path.Combine(_environment.WebRootPath, "images", "books");

                Directory.CreateDirectory(thuMucAnh);

                string tenFileMoi = Guid.NewGuid().ToString() + phanMoRong;

                string duongDanFile = Path.Combine(thuMucAnh,tenFileMoi);

                using (var stream = new FileStream(duongDanFile, FileMode.Create))
                {
                    await anhBiaFile.CopyToAsync(stream);
                }

                sach.AnhBia = "/images/books/" + tenFileMoi;
            }

            _context.Sachs.Add(sach);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit(int? maSach)
        {
            if (maSach == null)
            {
                ViewBag.HienFormSua = false;
                return View(new Sach());
            }

            Sach? sachTimThay = _context.Sachs.FirstOrDefault(s => s.MaSach == maSach);

            if (sachTimThay == null)
            {
                ViewBag.HienFormSua = false;
                ViewBag.ThongBaoLoi = $"Không tồn tại sách có mã ID = {maSach}";
                return View(new Sach());
            }

            ViewBag.HienFormSua = true;
            NapDanhSachTheLoai(sachTimThay.MaTheLoai);
            return View(sachTimThay);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Sach sach, IFormFile? anhBiaFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.HienFormSua = true;
                NapDanhSachTheLoai(sach.MaTheLoai);
                return View(sach);
            }

            Sach? sachCu = _context.Sachs.FirstOrDefault(s => s.MaSach == sach.MaSach);

            if (sachCu == null)
            {
                return Content($"Không tìm thấy sách có mã: {sach.MaSach}");
            }

            bool theLoaiTonTai = _context.TheLoais.Any(t => t.MaTheLoai == sach.MaTheLoai);

            if (!theLoaiTonTai)
            {
                ModelState.AddModelError(
                    "MaTheLoai",
                    "Thể loại không tồn tại!"
                );

                ViewBag.HienFormSua = true;
                NapDanhSachTheLoai(sach.MaTheLoai);
                return View(sach);
            }

            sach.TenSach = sach.TenSach.Trim();

            bool daTonTai = _context.Sachs.Any(s => s.MaSach != sach.MaSach && s.TenSach.ToLower() == sach.TenSach.ToLower());

            if (daTonTai)
            {
                ModelState.AddModelError(
                    "TenSach",
                    "Tên sách đã tồn tại trong hệ thống!"
                );

                ViewBag.HienFormSua = true;
                NapDanhSachTheLoai(sach.MaTheLoai);
                return View(sach);
            }

            ViewBag.TenCu = sachCu.TenSach;
            ViewBag.TacGiaCu = sachCu.TacGia;
            ViewBag.GiaCu = sachCu.Gia.ToString("N0");
            ViewBag.SoLuongCu = sachCu.SoLuong;
            ViewBag.TenTheLoaiCu = _context.TheLoais.Where(t => t.MaTheLoai == sachCu.MaTheLoai).Select(t => t.TenTheLoai).FirstOrDefault();

            ViewBag.MoTaCu = sachCu.MoTa;
            ViewBag.AnhBiaCu = sachCu.AnhBia;

            ViewBag.TenTheLoaiMoi = _context.TheLoais.Where(t => t.MaTheLoai == sach.MaTheLoai).Select(t => t.TenTheLoai).FirstOrDefault();

            ViewBag.AnhBiaMoi = null;
            ViewBag.TenFileAnhTam = null;

            if (anhBiaFile != null)
            {
                if (anhBiaFile.Length == 0)
                {
                    ModelState.AddModelError(
                        "AnhBia",
                        "File ảnh không hợp lệ!"
                    );
                }
                else if (anhBiaFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "AnhBia",
                        "Ảnh không được vượt quá 5 MB!"
                    );
                }
                else
                {
                    string phanMoRong = Path.GetExtension(anhBiaFile.FileName).ToLowerInvariant();

                    string[] dinhDangChoPhep ={".jpg", ".jpeg", ".png", ".webp"};

                    if (!dinhDangChoPhep.Contains(phanMoRong))
                    {
                        ModelState.AddModelError(
                            "AnhBia",
                            "Chỉ chấp nhận ảnh JPG, JPEG, PNG hoặc WebP!"
                        );
                    }
                    else
                    {
                        string thuMucTam = Path.Combine(_environment.WebRootPath, "images", "temp");

                        Directory.CreateDirectory(thuMucTam);

                        string tenFileAnhTam =Guid.NewGuid().ToString() + phanMoRong;

                        string duongDanTam = Path.Combine(thuMucTam,tenFileAnhTam);

                        using (var stream = new FileStream(duongDanTam,FileMode.Create))
                        {
                            await anhBiaFile.CopyToAsync(stream);
                        }

                        ViewBag.TenFileAnhTam = tenFileAnhTam;
                        ViewBag.AnhBiaMoi ="/images/temp/" + tenFileAnhTam;
                    }
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.HienFormSua = true;
                    NapDanhSachTheLoai(sach.MaTheLoai);
                    return View(sach);
                }
            }

            ViewBag.HienFormSua = false;
            ViewBag.HienBoxXacNhan = true;

            NapDanhSachTheLoai(sach.MaTheLoai);

            return View(sach);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmEdit(Sach sach, string? tenFileAnhTam)
        {
            Sach? sachCu = _context.Sachs.FirstOrDefault(s => s.MaSach == sach.MaSach);

            if (sachCu == null)
            {
                return Content($"Không tìm thấy sách có mã: {sach.MaSach}");
            }

            sach.TenSach = sach.TenSach.Trim();

            bool theLoaiTonTai = _context.TheLoais.Any(t => t.MaTheLoai == sach.MaTheLoai);

            if (!theLoaiTonTai)
            {
                ModelState.AddModelError(
                    "MaTheLoai",
                    "Thể loại không tồn tại!"
                );

                ViewBag.HienFormSua = true;
                ViewBag.HienBoxXacNhan = false;

                NapDanhSachTheLoai(sach.MaTheLoai);
                return View("Edit", sach);
            }

            bool daTonTai = _context.Sachs.Any(s => s.MaSach != sach.MaSach && s.TenSach.ToLower() == sach.TenSach.ToLower());

            if (daTonTai)
            {
                ModelState.AddModelError(
                    "TenSach",
                    "Tên sách đã tồn tại trong hệ thống!"
                );

                ViewBag.HienFormSua = true;
                ViewBag.HienBoxXacNhan = false;

                NapDanhSachTheLoai(sach.MaTheLoai);
                return View("Edit", sach);
            }

            string? anhBiaCu = sachCu.AnhBia;

            string? duongDanAnhMoi = null;
            string? duongDanFileMoi = null;

            if (!string.IsNullOrWhiteSpace(tenFileAnhTam))
            {
                if (Path.GetFileName(tenFileAnhTam) != tenFileAnhTam)
                {
                    return BadRequest("Tên file không hợp lệ!");
                }

                string thuMucTam = Path.Combine( _environment.WebRootPath, "images", "temp");

                string thuMucSach = Path.Combine(_environment.WebRootPath, "images", "books");

                string duongDanTam = Path.Combine(thuMucTam, tenFileAnhTam);

                if (!System.IO.File.Exists(duongDanTam))
                {
                    return BadRequest("Không tìm thấy ảnh tạm!");
                }

                string phanMoRong = Path.GetExtension(tenFileAnhTam).ToLowerInvariant();

                string[] dinhDangChoPhep ={".jpg", ".jpeg", ".png", ".webp"};

                if (!dinhDangChoPhep.Contains(phanMoRong))
                {
                    return BadRequest("Định dạng ảnh không hợp lệ!");
                }

                Directory.CreateDirectory(thuMucSach);

                string tenFileMoi = Guid.NewGuid().ToString() + phanMoRong;

                duongDanFileMoi = Path.Combine(thuMucSach, tenFileMoi);

                System.IO.File.Move(duongDanTam, duongDanFileMoi);

                duongDanAnhMoi = "/images/books/" + tenFileMoi;
            }

            sachCu.TenSach = sach.TenSach;
            sachCu.TacGia = sach.TacGia;
            sachCu.Gia = sach.Gia;
            sachCu.SoLuong = sach.SoLuong;
            sachCu.MaTheLoai = sach.MaTheLoai;
            sachCu.MoTa = sach.MoTa;

            if (duongDanAnhMoi != null)
            {
                sachCu.AnhBia = duongDanAnhMoi;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Nếu Database cập nhật thất bại,
                // cố gắng đưa ảnh mới về thư mục tạm
                if (duongDanFileMoi != null && System.IO.File.Exists(duongDanFileMoi))
                {
                    System.IO.File.Move(duongDanFileMoi,
                        Path.Combine(_environment.WebRootPath,"images","temp",
                            Path.GetFileName(duongDanFileMoi)
                        )
                    );
                }

                throw;
            }

            // 7. Chỉ xóa ảnh cũ sau khi Database cập nhật thành công
            if (!string.IsNullOrWhiteSpace(anhBiaCu) &&
                duongDanAnhMoi != null)
            {
                string tenAnhCu = Path.GetFileName(anhBiaCu);

                string duongDanAnhCu = Path.Combine(_environment.WebRootPath,"images","books",tenAnhCu);

                // Không xóa nếu ảnh cũ đang được sách khác sử dụng
                bool anhConDuocSuDung = _context.Sachs.Any(s => s.MaSach != sach.MaSach &&s.AnhBia == anhBiaCu);

                if (!anhConDuocSuDung && System.IO.File.Exists(duongDanAnhCu))
                {
                    System.IO.File.Delete(duongDanAnhCu);
                }
            }

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(int? idSach)
        {
            if (idSach == null)
            {
                ViewBag.HienFormXoa = false;
                return View(new Sach());
            }

            Sach? sachTimThay = _context.Sachs.Include(s => s.TheLoai).FirstOrDefault(s => s.MaSach == idSach);

            if (sachTimThay == null)
            {
                ViewBag.HienFormXoa = false;
                ViewBag.ThongBaoLoi = $"Không tồn tại sách có mã ID = {idSach}";
                return View(new Sach());
            }
            ViewBag.TenTheLoai = sachTimThay.TheLoai?.TenTheLoai ?? "Chưa phân loại";
            ViewBag.HienFormXoa = true;
            return View(sachTimThay);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(int? idSach)
        {
            Sach? sachCanXoa = _context.Sachs.FirstOrDefault(s => s.MaSach == idSach);

            if (sachCanXoa == null)
            {
                return Content($"Không tìm thấy sách có mã: {idSach}");
            }

            string? anhBiaCu = sachCanXoa.AnhBia;

            _context.Sachs.Remove(sachCanXoa);
            _context.SaveChanges();

            // Kiểm tra ảnh có còn được sách khác sử dụng không
            if (!string.IsNullOrEmpty(anhBiaCu))
            {
                bool anhConDuocSuDung = _context.Sachs.Any(s => s.AnhBia == anhBiaCu);

                if (!anhConDuocSuDung)
                {
                    string thuMucAnh = Path.Combine(_environment.WebRootPath,"images","books");

                    string tenFileAnh = Path.GetFileName(anhBiaCu);

                    // Chỉ xử lý file nằm trong thư mục ảnh sách
                    if (anhBiaCu.StartsWith("/images/books/",StringComparison.OrdinalIgnoreCase))
                    {
                        string duongDanAnh = Path.Combine(thuMucAnh,tenFileAnh);

                        if (System.IO.File.Exists(duongDanAnh))
                        {
                            System.IO.File.Delete(duongDanAnh);
                        }
                    }
                }
            }

            return RedirectToAction("Index");
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> About()
        {
            var danhSachSach = await _context.Sachs.AsNoTracking().ToListAsync();

            ViewBag.SoDauSach = danhSachSach.Count;
            ViewBag.TongTonKho = danhSachSach.Sum(s => s.SoLuong);
            ViewBag.TongGiaTri = danhSachSach.Sum(s => s.SoLuong * s.Gia);
            ViewBag.SoSachHetHang = danhSachSach.Count(s => s.SoLuong == 0);


            ViewBag.TongDonHang = await _context.DonHangs.CountAsync();

            ViewBag.DonHangChoXacNhan = await _context.DonHangs.CountAsync(dh => dh.TrangThai == "Chờ Xác Nhận");

            ViewBag.DonHangThanhCong = await _context.DonHangs.CountAsync(dh => dh.TrangThai == "Giao Dịch Thành Công");

            ViewBag.SoSachDaBan = await _context.ChiTietDonHangs.Where(ct => ct.DonHang != null && ct.DonHang.TrangThai == "Giao Dịch Thành Công").SumAsync(ct => (int?)ct.SoLuong) ?? 0;

            ViewBag.TongDoanhThu = await _context.DonHangs.Where(dh => dh.TrangThai == "Giao Dịch Thành Công").SumAsync(dh => (decimal?)dh.TongTien) ?? 0;

            var thoiGianHienTai = DateTime.Now;

            var dauThang = new DateTime(thoiGianHienTai.Year,thoiGianHienTai.Month,1).ToUniversalTime();

            var dauThangSau = new DateTime(thoiGianHienTai.Year,thoiGianHienTai.Month,1).AddMonths(1).ToUniversalTime();

            ViewBag.DoanhThuThang = await _context.DonHangs
                .Where(dh =>dh.TrangThai == "Giao Dịch Thành Công" && dh.NgayDat >= dauThang && dh.NgayDat < dauThangSau)
                .SumAsync(dh => (decimal?)dh.TongTien) ?? 0;


            var donHangMoiNhat = await _context.DonHangs.AsNoTracking().Include(dh => dh.User).OrderByDescending(dh => dh.NgayDat).Take(5).ToListAsync();

            return View(donHangMoiNhat);
        }


    }
}
