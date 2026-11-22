using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenAdmin]
    public class QuanLyDanhGiaController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index(string trangThai)
        {
            var dsDanhGia = db.DanhGias
                .Include(d => d.SanPham)
                .Include(d => d.NguoiDung)
                .AsQueryable();

            if (trangThai == "cho-duyet")
            {
                dsDanhGia = dsDanhGia.Where(d => !d.DaDuyet);
            }
            else if (trangThai == "da-duyet")
            {
                dsDanhGia = dsDanhGia.Where(d => d.DaDuyet);
            }

            ViewBag.TrangThaiLoc = trangThai;
            return View(dsDanhGia.OrderByDescending(d => d.NgayDanhGia).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Duyet(int id)
        {
            var danhGia = db.DanhGias.Find(id);
            if (danhGia == null)
            {
                return HttpNotFound();
            }

            danhGia.DaDuyet = true;
            db.SaveChanges();
            CapNhatSaoSanPham(danhGia.MaSanPham);
            db.SaveChanges();

            TempData["ThongBao"] = "Đã duyệt đánh giá của khách.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoDuyet(int id)
        {
            var danhGia = db.DanhGias.Find(id);
            if (danhGia == null)
            {
                return HttpNotFound();
            }

            danhGia.DaDuyet = false;
            db.SaveChanges();
            CapNhatSaoSanPham(danhGia.MaSanPham);
            db.SaveChanges();

            TempData["ThongBao"] = "Đã ẩn đánh giá khỏi trang sản phẩm.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            var danhGia = db.DanhGias.Find(id);
            if (danhGia == null)
            {
                return HttpNotFound();
            }

            int maSanPham = danhGia.MaSanPham;
            db.DanhGias.Remove(danhGia);
            db.SaveChanges();
            CapNhatSaoSanPham(maSanPham);
            db.SaveChanges();

            TempData["ThongBao"] = "Đã xóa đánh giá.";
            return RedirectToAction("Index");
        }

        private void CapNhatSaoSanPham(int maSanPham)
        {
            var sanPham = db.SanPhams.Find(maSanPham);
            if (sanPham == null)
            {
                return;
            }

            var dsDaDuyet = db.DanhGias
                .Where(d => d.MaSanPham == maSanPham && d.DaDuyet)
                .ToList();

            if (dsDaDuyet.Count > 0)
            {
                sanPham.Sao = (int)Math.Round(dsDaDuyet.Average(d => d.Sao));
            }
        }
    }
}