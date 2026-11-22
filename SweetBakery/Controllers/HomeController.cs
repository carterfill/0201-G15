using System;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    public class HomeController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index()
        {
            ViewBag.DanhMucs = db.DanhMucs.OrderBy(d => d.MaDanhMuc).ToList();
            var banhNoiBat = db.SanPhams
                .Where(s => s.SoLuongTon > 0)
                .OrderByDescending(s => s.DaBan)
                .Take(8)
                .ToList();
            return View(banhNoiBat);
        }

        [ChildActionOnly]
        public ActionResult DanhMucFooter()
        {
            var danhMucs = db.DanhMucs.OrderBy(d => d.MaDanhMuc).ToList();
            return PartialView(danhMucs);
        }

        public ActionResult LienHe()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuiLienHe(string hoTen, string email, string noiDung)
        {
            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(noiDung))
            {
                TempData["ThongBao"] = "Vui lòng nhập đầy đủ họ tên, email và nội dung tin nhắn.";
                return RedirectToAction("LienHe");
            }
            if (!email.Contains("@") || !email.Contains("."))
            {
                TempData["ThongBao"] = "Email không đúng định dạng.";
                return RedirectToAction("LienHe");
            }
            if (hoTen.Trim().Length > 100 || email.Trim().Length > 150 || noiDung.Trim().Length > 1000)
            {
                TempData["ThongBao"] = "Nội dung tin nhắn quá dài. Vui lòng rút ngắn lại.";
                return RedirectToAction("LienHe");
            }

            db.LienHes.Add(new LienHe
            {
                HoTen = hoTen.Trim(),
                Email = email.Trim(),
                NoiDung = noiDung.Trim(),
                Loai = SweetBakery.Models.LienHe.LoaiLienHe,
                NgayGui = DateTime.Now,
                DaXuLy = false
            });
            db.SaveChanges();

            TempData["ThongBao"] = "Cảm ơn bạn đã gửi tin nhắn! Sweet Bakery sẽ phản hồi trong thời gian sớm nhất.";
            return RedirectToAction("LienHe");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKyNhanTin(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            {
                TempData["ThongBao"] = "Vui lòng nhập email hợp lệ để đăng ký nhận tin.";
                return RedirectToAction("Index");
            }
            if (email.Trim().Length > 150)
            {
                TempData["ThongBao"] = "Email quá dài, vui lòng kiểm tra lại.";
                return RedirectToAction("Index");
            }

            email = email.Trim();
            bool daDangKy = db.LienHes.Any(l => l.Loai == SweetBakery.Models.LienHe.LoaiNhanTin && l.Email == email);
            if (daDangKy)
            {
                TempData["ThongBao"] = "Email này đã đăng ký nhận tin trước đó.";
                return RedirectToAction("Index");
            }

            db.LienHes.Add(new LienHe
            {
                HoTen = "Khách nhận tin",
                Email = email,
                NoiDung = "Đăng ký nhận tin khuyến mãi",
                Loai = SweetBakery.Models.LienHe.LoaiNhanTin,
                NgayGui = DateTime.Now,
                DaXuLy = true
            });
            db.SaveChanges();

            TempData["ThongBao"] = "Đăng ký nhận tin thành công! Sweet Bakery sẽ gửi ưu đãi mới nhất đến bạn.";
            return RedirectToAction("Index");
        }
    }
}