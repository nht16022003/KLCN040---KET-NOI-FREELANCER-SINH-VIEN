using System.Security.Claims;
using FreelancerStudent.Web.Services.Interfaces;
using FreelancerStudent.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using FreelancerStudent.Web.Helpers;

namespace FreelancerStudent.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthWebService _authWebService; //Khai báo để sử dụng serviceswweb
        private readonly IMinhChungWebService _minhChungWebService;

        public AccountController(IAuthWebService authWebService, IMinhChungWebService minhChungWebService)
        {
            _authWebService = authWebService;
            _minhChungWebService = minhChungWebService;
        }

        [HttpGet]
        public IActionResult QuenMatKhau() => View(new ForgotPasswordViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(8192)]
        public async Task<IActionResult> QuenMatKhau(ForgotPasswordViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _authWebService.QuenMatKhauAsync(model, cancellationToken);
            if (!result.success)
            {
                ModelState.AddModelError(string.Empty, result.message!);
                return View(model);
            }

            TempData["RecoveryMessage"] = result.message;
            TempData["RecoveryEmail"] = model.Email.Trim();
            return RedirectToAction(nameof(DatLaiMatKhau));
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult DatLaiMatKhau() => View(new ResetPasswordViewModel
        {
            Email = TempData["RecoveryEmail"] as string ?? string.Empty
        });

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(8192)]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> DatLaiMatKhau(ResetPasswordViewModel model, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var result = await _authWebService.DatLaiMatKhauAsync(model, cancellationToken);
                if (result.success)
                {
                    TempData["PasswordResetCompleted"] = result.message;
                    return RedirectToAction(nameof(DatLaiMatKhau));
                }

                ModelState.AddModelError(string.Empty, result.message!);
            }

            return View(new ResetPasswordViewModel { Email = model.Email });
        }

        [HttpGet]
        public async Task<IActionResult> DangKy(int? role = null)
        {
            var maUser = HttpContext.Session.GetInt32("maUser");
            if (User.Identity?.IsAuthenticated == true && maUser.HasValue)
            {
                return RedirectToAction("Index", "Home");
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }

            var model = new DangKyViewModel();
            if (role.HasValue && (role.Value == 1 || role.Value == 2))
            {
                model.marole = role.Value;
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DangKy(DangKyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); //trả về DangKy và truyền vào DangKyViewModel
            }

            var ketqua_reponse_api_dangky = await _authWebService.DangKyAsync(model);

            if (ketqua_reponse_api_dangky.success)
            {
                TempData["SuccessMessage"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập!";
                return RedirectToAction("DangNhap", "Account");
            }
            ModelState.AddModelError(string.Empty, ketqua_reponse_api_dangky.message!);


            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> DangNhap()
        {
            var maUser = HttpContext.Session.GetInt32("maUser");
            if (User.Identity?.IsAuthenticated == true && maUser.HasValue)
            {
                return RedirectToAction("Index", "Home");
            }

            // Nếu cookie trình duyệt còn nhưng server đã restart mất Session, tự động xóa cookie cũ
            if (User.Identity?.IsAuthenticated == true)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }

            return View(new DangNhapViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> DangNhap(DangNhapViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            //Gọi API Service để đăng nhập
            var ketqua_dangnhap = await _authWebService.DangNhapAsync(model);

            if (!ketqua_dangnhap.success || ketqua_dangnhap.data == null)
            {
                if (ketqua_dangnhap.data != null && ketqua_dangnhap.data.hetHanNienKhoa)
                {
                    // Thiết lập Session hạn chế để sinh viên có thể xem thông báo, nộp lại minh chứng hoặc đăng xuất
                    HttpContext.Session.SetInt32("maUser", ketqua_dangnhap.data.maUser);
                    HttpContext.Session.SetString("hovaten", ketqua_dangnhap.data.hovaten);
                    HttpContext.Session.SetString("tenRole", ketqua_dangnhap.data.tenrole);
                    HttpContext.Session.SetString("HetHanNienKhoa", "true");
                    HttpContext.Session.SetString("ThongBaoNienKhoa", NienKhoaHelper.ThongBaoHetHan);

                    TempData["ErrorMessage"] = NienKhoaHelper.ThongBaoHetHan;
                    ModelState.AddModelError(string.Empty, NienKhoaHelper.ThongBaoHetHan);
                    ViewBag.HetHanNienKhoa = true;
                    ViewBag.ThongBaoNienKhoa = NienKhoaHelper.ThongBaoHetHan;
                    return View(model);
                }

                ModelState.AddModelError(string.Empty, ketqua_dangnhap.message!);
                return View(model);
            }

            var user = ketqua_dangnhap.data;

            // Kiểm tra trường hợp tài khoản sinh viên hết hạn niên khóa
            if (user.hetHanNienKhoa)
            {
                HttpContext.Session.SetInt32("maUser", user.maUser);
                HttpContext.Session.SetString("hovaten", user.hovaten);
                HttpContext.Session.SetString("tenRole", user.tenrole);
                HttpContext.Session.SetString("HetHanNienKhoa", "true");
                HttpContext.Session.SetString("ThongBaoNienKhoa", NienKhoaHelper.ThongBaoHetHan);

                TempData["ErrorMessage"] = NienKhoaHelper.ThongBaoHetHan;
                ModelState.AddModelError(string.Empty, NienKhoaHelper.ThongBaoHetHan);
                ViewBag.HetHanNienKhoa = true;
                ViewBag.ThongBaoNienKhoa = NienKhoaHelper.ThongBaoHetHan;
                return View(model);
            }



            //Lưu thông tin session cho View/Layout
            HttpContext.Session.SetInt32("maUser", user.maUser);
            HttpContext.Session.SetString("hovaten", user.hovaten);
            HttpContext.Session.SetString("tenRole", user.tenrole);
            HttpContext.Session.SetString("UserAvatar", user.avatarUrl ?? "");

            //Cấp Cookie claims dùng để phân quyền
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.maUser.ToString()),
                new Claim(ClaimTypes.Name, user.hovaten),
                new Claim(ClaimTypes.Email,user.email),
                new Claim(ClaimTypes.Role, user.tenrole)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            /*
             var authProperties = new AuthenticationProperties
             {
                 IsPersistent = model.RememberMe,
                 ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
             };

            */
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            TempData["SuccessMessage"] = $"Chào mừng bạn trở lại, {user.hovaten}!";

            //Kiểm tra tên role để chuyển trang
            var tenRole_ = HttpContext.Session.GetString("tenRole");



            switch (tenRole_)
            {
                case "Admin":
                    return RedirectToAction("Index", "Admin");
                case "NhaTuyenDung":
                    return RedirectToAction("Index", "FreelancerStudent");
                case "FreelancerStudent":
                    return RedirectToAction("Index", "JobPost");

                default:
                    return RedirectToAction("Index", "Home");
            }

        }

        [HttpPost, HttpGet]


        public async Task<IActionResult> DangXuat()
        {
            //Xóa cookie
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            //Xóa toàn bộ dữ liệu trong session
            HttpContext.Session.Clear();

            //Chuyển hướng về login
            return RedirectToAction("DangNhap", "Account");
        }



        //Tuấn Anh
        [HttpGet]
        public async Task<IActionResult> ThietLapTaiKhoan(string tab = "thongtin")
        {
            var maUser =
                HttpContext.Session.GetInt32("maUser");

            if (maUser == null)
            {
                return RedirectToAction(
                    "DangNhap",
                    "Account"
                );
            }

            var ketQua =
                await _authWebService
                    .LayThongTinTaiKhoanAsync(maUser.Value);

            if (!ketQua.success || ketQua.data == null)
            {
                TempData["ErrorMessage"] =
                    ketQua.message
                    ?? "Không lấy được thông tin tài khoản.";

                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }

            ViewBag.Tab = tab;

            return View(ketQua.data);
        }


        //Tuấn Anh
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatThongTinTaiKhoan(CapNhatThongTinTaiKhoanViewModel model)
        {
            var maUser =
                HttpContext.Session.GetInt32("maUser");

            if (maUser == null)
            {
                return RedirectToAction("DangNhap");
            }

            // Không tin maUser gửi từ HTML
            model.maUser = maUser.Value;

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Thông tin nhập chưa hợp lệ.";

                return RedirectToAction(
                    "ThietLapTaiKhoan",
                    new { tab = "thongtin" }
                );
            }

            var ketQua =
                await _authWebService
                    .CapNhatThongTinTaiKhoanAsync(model);

            if (!ketQua.success)
            {
                TempData["ErrorMessage"] =
                    ketQua.message;

                return RedirectToAction(
                    "ThietLapTaiKhoan",
                    new { tab = "thongtin" }
                );
            }

            // Cập nhật tên trên Header luôn
            if (ketQua.data != null)
            {
                HttpContext.Session.SetString(
                    "hovaten",
                    ketQua.data.hovaten
                );
            }

            TempData["SuccessMessage"] =
                "Cập nhật thông tin thành công!";

            return RedirectToAction(
                "ThietLapTaiKhoan",
                new { tab = "thongtin" }
            );
        }


        //Tuấn Anh
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatAvatar(IFormFile avatar)
        {
            var maUser = HttpContext.Session.GetInt32("maUser");

            if (maUser == null)
            {
                return RedirectToAction("DangNhap", "Account");
            }

            if (avatar == null || avatar.Length == 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn ảnh.";

                return RedirectToAction(
                    "ThietLapTaiKhoan",
                    new { tab = "thongtin" }
                );
            }

            // Giới hạn 5MB
            if (avatar.Length > 5 * 1024 * 1024)
            {
                TempData["ErrorMessage"] =
                    "Dung lượng ảnh không được vượt quá 5MB.";

                return RedirectToAction(
                    "ThietLapTaiKhoan",
                    new { tab = "thongtin" }
                );
            }

            var extension =
                Path.GetExtension(avatar.FileName).ToLower();

            var allowedExtensions = new[]
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            if (!allowedExtensions.Contains(extension))
            {
                TempData["ErrorMessage"] =
                    "Chỉ hỗ trợ ảnh JPG, JPEG, PNG hoặc WEBP.";

                return RedirectToAction(
                    "ThietLapTaiKhoan",
                    new { tab = "thongtin" }
                );
            }

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "avatars"
            );

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fileName =
                $"avatar_{maUser}_{Guid.NewGuid():N}{extension}";

            var filePath =
                Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(
                filePath,
                FileMode.Create))
            {
                await avatar.CopyToAsync(stream);
            }

            var avatarUrl =
                $"/uploads/avatars/{fileName}";

            // Bước tiếp theo sẽ gửi avatarUrl xuống API
            var ketQua =
                await _authWebService.CapNhatAvatarAsync(
                    maUser.Value,
                    avatarUrl
                );

            if (!ketQua.success)
            {
                // Nếu DB không cập nhật được thì xóa file vừa upload
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                TempData["ErrorMessage"] =
                    ketQua.message ?? "Cập nhật avatar thất bại.";

                return RedirectToAction(
                    "ThietLapTaiKhoan",
                    new { tab = "thongtin" }
                );
            }

            HttpContext.Session.SetString(
                "UserAvatar",
                avatarUrl
            );

            TempData["SuccessMessage"] =
                "Cập nhật ảnh đại diện thành công!";

            return RedirectToAction(
                "ThietLapTaiKhoan",
                new { tab = "thongtin" }
            );
        }

        //Tuấn Anh
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(
            DoiMatKhauViewModel model)
        {
            var maUser = HttpContext.Session.GetInt32("maUser");

            if (maUser == null)
            {
                return RedirectToAction("DangNhap", "Account");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Vui lòng nhập đầy đủ thông tin mật khẩu.";

                return RedirectToAction(
                    "ThietLapTaiKhoan",
                    new { tab = "baomat" }
                );
            }

            var ketQua = await _authWebService.DoiMatKhauAsync(
                maUser.Value,
                model
            );

            if (!ketQua.success)
            {
                TempData["ErrorMessage"] = ketQua.message;

                return RedirectToAction(
                    "ThietLapTaiKhoan",
                    new { tab = "baomat" }
                );
            }

            TempData["SuccessMessage"] =
                "Đổi mật khẩu thành công!";

            return RedirectToAction("Index", "Home");
        }

        #region Minh Chứng Sinh Viên (Quét Thẻ SV)

        [HttpGet]
        public async Task<IActionResult> MinhChung()
        {
            var maUser = HttpContext.Session.GetInt32("maUser");
            if (maUser == null)
            {
                return RedirectToAction("DangNhap", "Account");
            }

            var viewModel = new MinhChungIndexViewModel();

            var thongTinRes = await _minhChungWebService.LayThongTinHienTaiAsync(maUser.Value);
            if (thongTinRes.success && thongTinRes.data != null)
            {
                viewModel.ThongTinSinhVien = thongTinRes.data;
            }

            var lichSuRes = await _minhChungWebService.LayLichSuMinhChungAsync(maUser.Value);
            if (lichSuRes.success && lichSuRes.data != null)
            {
                viewModel.DanhSachMinhChung = lichSuRes.data;
            }

            var chuyenNganhRes = await _minhChungWebService.LayDanhSachChuyenNganhAsync();
            if (chuyenNganhRes.success && chuyenNganhRes.data != null)
            {
                viewModel.DanhSachChuyenNganh = chuyenNganhRes.data;
            }

            var xacThucRes = await _minhChungWebService.KiemTraTrangThaiXacThucAsync(maUser.Value);
            if (xacThucRes.data != null)
            {
                viewModel.TrangThaiXacThuc = xacThucRes.data;
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> PheDuyetMinhChung(int maMinhChung, bool chapNhan = true, string? lyDoTuChoi = null)
        {
            var result = await _minhChungWebService.PheDuyetMinhChungAsync(maMinhChung, chapNhan, lyDoTuChoi);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> QuetTheSinhVien(IFormFile file)
        {
            var maUser = HttpContext.Session.GetInt32("maUser");
            if (maUser == null)
            {
                return Json(new { success = false, message = "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại." });
            }

            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "Vui lòng chọn hoặc chụp ảnh thẻ sinh viên." });
            }

            var result = await _minhChungWebService.QuetTheSinhVienAsync(file, maUser.Value);
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> XacNhanTheSinhVien([FromBody] XacNhanTheSinhVienViewModel model)
        {
            var maUser = HttpContext.Session.GetInt32("maUser");
            if (maUser == null)
            {
                return Json(new { success = false, message = "Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại." });
            }

            if (model == null)
            {
                return Json(new { success = false, message = "Dữ liệu xác nhận không hợp lệ." });
            }

            // Bảo mật: Luôn dùng maUser từ session người dùng đăng nhập hiện tại
            model.MaUser = maUser.Value;

            var result = await _minhChungWebService.XacNhanTheSinhVienAsync(model);
            if (result.success)
            {
                // Cập nhật lại session tên người dùng nếu có thay đổi
                if (!string.IsNullOrWhiteSpace(model.HoVaTen))
                {
                    HttpContext.Session.SetString("hovaten", model.HoVaTen);
                }
            }

            return Json(result);
        }

        #endregion
    }
}