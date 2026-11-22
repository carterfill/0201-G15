using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    public class TaiKhoanController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult DangNhap(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(string email, string matKhau, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ Email và Mật khẩu!";
                return View();
            }

            var nguoiDung = db.NguoiDungs.FirstOrDefault(n => n.Email == email);
            if (nguoiDung == null || !BaoMat.KiemTraMatKhau(matKhau, nguoiDung.MatKhau))
            {
                ViewBag.Loi = "Email hoặc mật khẩu không đúng! Vui lòng thử lại.";
                return View();
            }

            Session["MaNguoiDung"] = nguoiDung.MaNguoiDung;
            Session["HoTen"] = nguoiDung.HoTen;
            Session["VaiTro"] = nguoiDung.VaiTro;

            TempData["ThongBao"] = "Đăng nhập thành công! Xin chào " + nguoiDung.HoTen + " 👋";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (nguoiDung.VaiTro == "admin")
            {
                return RedirectToAction("Index", "QuanLyDashboard");
            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(NguoiDung nguoiDung, string xacNhanMatKhau)
        {
            if (string.IsNullOrEmpty(xacNhanMatKhau))
            {
                ModelState.AddModelError("XacNhanMatKhau", "Vui lòng nhập lại mật khẩu");
            }
            else if (xacNhanMatKhau != nguoiDung.MatKhau)
            {
                ModelState.AddModelError("XacNhanMatKhau", "Mật khẩu nhập lại không khớp");
            }

            var emailDaTonTai = db.NguoiDungs.Any(n => n.Email == nguoiDung.Email);
            if (emailDaTonTai)
            {
                ModelState.AddModelError("Email", "Email này đã được đăng ký, vui lòng dùng email khác");
            }

            if (ModelState.IsValid)
            {
                nguoiDung.VaiTro = "khach";
                nguoiDung.MatKhau = BaoMat.BamMatKhau(nguoiDung.MatKhau);
                db.NguoiDungs.Add(nguoiDung);
                db.SaveChanges();

                TempData["ThongBao"] = "Đăng ký thành viên thành công! Mời bạn đăng nhập để mua sắm 🎂";
                return RedirectToAction("DangNhap");
            }

            return View(nguoiDung);
        }

        [QuyenKhach]
        public ActionResult HoSo()
        {
            var nguoiDung = db.NguoiDungs.Find((int)Session["MaNguoiDung"]);
            if (nguoiDung == null)
            {
                Session.Clear();
                return RedirectToAction("DangNhap");
            }
            return View(nguoiDung);
        }

        [HttpPost]
        [QuyenKhach]
        [ValidateAntiForgeryToken]
        public ActionResult HoSo(string hoTen, string soDienThoai, string diaChi, string matKhauMoi)
        {
            var nguoiDung = db.NguoiDungs.Find((int)Session["MaNguoiDung"]);
            if (nguoiDung == null)
            {
                Session.Clear();
                return RedirectToAction("DangNhap");
            }

            if (string.IsNullOrEmpty(hoTen))
            {
                ViewBag.Loi = "Vui lòng nhập họ và tên!";
                return View(nguoiDung);
            }

            if (!string.IsNullOrEmpty(matKhauMoi) && matKhauMoi.Length < 6)
            {
                ViewBag.Loi = "Mật khẩu mới phải có ít nhất 6 ký tự!";
                return View(nguoiDung);
            }
            if (hoTen.Length > 100
                || (soDienThoai != null && soDienThoai.Length > 15)
                || (diaChi != null && diaChi.Length > 255))
            {
                ViewBag.Loi = "Thông tin cá nhân quá dài, vui lòng kiểm tra lại.";
                return View(nguoiDung);
            }

            nguoiDung.HoTen = hoTen;
            nguoiDung.SoDienThoai = soDienThoai;
            nguoiDung.DiaChi = diaChi;
            if (!string.IsNullOrEmpty(matKhauMoi))
            {
                nguoiDung.MatKhau = BaoMat.BamMatKhau(matKhauMoi);
            }
            db.SaveChanges();

            Session["HoTen"] = nguoiDung.HoTen;
            TempData["ThongBao"] = "Đã cập nhật hồ sơ thành công!";
            return RedirectToAction("HoSo");
        }

        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}