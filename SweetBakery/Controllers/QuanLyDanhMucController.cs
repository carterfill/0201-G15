using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenAdmin]
    public class QuanLyDanhMucController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index()
        {
            var danhMucs = db.DanhMucs.OrderBy(d => d.MaDanhMuc).ToList();
            return View(danhMucs);
        }

        public ActionResult Them()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(DanhMuc danhMuc)
        {
            if (db.DanhMucs.Any(d => d.TenDanhMuc == danhMuc.TenDanhMuc))
            {
                ModelState.AddModelError("TenDanhMuc", "Tên danh mục này đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                db.DanhMucs.Add(danhMuc);
                db.SaveChanges();
                TempData["ThongBao"] = "Đã thêm danh mục [" + danhMuc.TenDanhMuc + "] thành công!";
                return RedirectToAction("Index");
            }
            return View(danhMuc);
        }

        public ActionResult Sua(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var danhMuc = db.DanhMucs.Find(id.Value);
            if (danhMuc == null)
            {
                return HttpNotFound();
            }
            return View(danhMuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(DanhMuc danhMuc)
        {
            if (db.DanhMucs.Any(d => d.TenDanhMuc == danhMuc.TenDanhMuc && d.MaDanhMuc != danhMuc.MaDanhMuc))
            {
                ModelState.AddModelError("TenDanhMuc", "Tên danh mục này đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                db.Entry(danhMuc).State = EntityState.Modified;
                db.SaveChanges();
                TempData["ThongBao"] = "Đã cập nhật danh mục [" + danhMuc.TenDanhMuc + "] thành công!";
                return RedirectToAction("Index");
            }
            return View(danhMuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            var danhMuc = db.DanhMucs.Find(id);
            if (danhMuc == null)
            {
                return HttpNotFound();
            }

            if (db.SanPhams.Any(s => s.MaDanhMuc == id))
            {
                TempData["ThongBao"] = "Không thể xóa danh mục [" + danhMuc.TenDanhMuc + "] vì còn có sản phẩm! Hãy xóa hoặc chuyển các bánh sang danh mục khác trước.";
                return RedirectToAction("Index");
            }

            db.DanhMucs.Remove(danhMuc);
            db.SaveChanges();
            TempData["ThongBao"] = "Đã xóa danh mục [" + danhMuc.TenDanhMuc + "] thành công!";
            return RedirectToAction("Index");
        }
    }
}