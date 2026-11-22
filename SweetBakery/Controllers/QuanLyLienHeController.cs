using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenAdmin]
    public class QuanLyLienHeController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index(string loai, bool? daXuLy)
        {
            var dsLienHe = db.LienHes.AsQueryable();

            if (!string.IsNullOrEmpty(loai))
            {
                dsLienHe = dsLienHe.Where(l => l.Loai == loai);
            }
            if (daXuLy.HasValue)
            {
                dsLienHe = dsLienHe.Where(l => l.DaXuLy == daXuLy.Value);
            }

            ViewBag.LoaiLoc = loai;
            ViewBag.DaXuLyLoc = daXuLy;
            return View(dsLienHe.OrderByDescending(l => l.NgayGui).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoiTrangThai(int id)
        {
            var lienHe = db.LienHes.Find(id);
            if (lienHe == null)
            {
                return HttpNotFound();
            }

            lienHe.DaXuLy = !lienHe.DaXuLy;
            db.SaveChanges();
            TempData["ThongBao"] = "Đã cập nhật trạng thái xử lý.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            var lienHe = db.LienHes.Find(id);
            if (lienHe == null)
            {
                return HttpNotFound();
            }

            db.LienHes.Remove(lienHe);
            db.SaveChanges();
            TempData["ThongBao"] = "Đã xóa tin nhắn.";
            return RedirectToAction("Index");
        }
    }
}