using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenAdmin]
    public class QuanLyPhanLoaiController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index(int maSanPham)
        {
            var sanPham = db.SanPhams.Find(maSanPham);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            ViewBag.SanPham = sanPham;
            var dsPhanLoai = db.PhanLoaiSanPhams
                .Where(p => p.MaSanPham == maSanPham)
                .OrderBy(p => p.Gia)
                .ToList();
            return View(dsPhanLoai);
        }

        public ActionResult Them(int maSanPham)
        {
            var sanPham = db.SanPhams.Find(maSanPham);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            ViewBag.SanPham = sanPham;
            return View(new PhanLoaiSanPham { MaSanPham = maSanPham });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(PhanLoaiSanPham phanLoai)
        {
            var sanPham = db.SanPhams.Find(phanLoai.MaSanPham);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            if (ModelState.IsValid)
            {
                if (phanLoai.GiaGoc.HasValue && phanLoai.GiaGoc.Value <= 0)
                {
                    phanLoai.GiaGoc = null;
                }

                var daCoTen = db.PhanLoaiSanPhams.Any(p =>
                    p.MaSanPham == phanLoai.MaSanPham
                    && p.TenPhanLoai == phanLoai.TenPhanLoai);
                if (daCoTen)
                {
                    ModelState.AddModelError("TenPhanLoai", "Tên phân loại này đã tồn tại cho bánh đang chọn.");
                }
                else
                {
                    phanLoai.DaBan = 0;
                    db.PhanLoaiSanPhams.Add(phanLoai);
                    db.SaveChanges();
                    SanPhamHelper.DongBo(db, sanPham);
                    db.SaveChanges();

                    TempData["ThongBao"] = "Đã thêm phân loại [" + phanLoai.TenPhanLoai + "].";
                    return RedirectToAction("Index", new { maSanPham = phanLoai.MaSanPham });
                }
            }

            ViewBag.SanPham = sanPham;
            return View(phanLoai);
        }

        public ActionResult Sua(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var phanLoai = db.PhanLoaiSanPhams
                .Include(p => p.SanPham)
                .FirstOrDefault(p => p.MaPhanLoai == id.Value);
            if (phanLoai == null)
            {
                return HttpNotFound();
            }

            ViewBag.SanPham = phanLoai.SanPham;
            return View(phanLoai);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(PhanLoaiSanPham phanLoai)
        {
            var phanLoaiCu = db.PhanLoaiSanPhams
                .Include(p => p.SanPham)
                .FirstOrDefault(p => p.MaPhanLoai == phanLoai.MaPhanLoai);
            if (phanLoaiCu == null)
            {
                return HttpNotFound();
            }

            if (phanLoai.GiaGoc.HasValue && phanLoai.GiaGoc.Value <= 0)
            {
                phanLoai.GiaGoc = null;
            }

            if (ModelState.IsValid)
            {
                if (db.PhanLoaiSanPhams.Any(p =>
                    p.MaPhanLoai != phanLoai.MaPhanLoai
                    && p.MaSanPham == phanLoaiCu.MaSanPham
                    && p.TenPhanLoai == phanLoai.TenPhanLoai))
                {
                    ModelState.AddModelError("TenPhanLoai", "Tên phân loại này đã tồn tại cho bánh đang chọn.");
                }
                else
                {
                    phanLoaiCu.TenPhanLoai = phanLoai.TenPhanLoai;
                    phanLoaiCu.Gia = phanLoai.Gia;
                    phanLoaiCu.GiaGoc = phanLoai.GiaGoc;
                    phanLoaiCu.SoLuongTon = phanLoai.SoLuongTon;
                    db.SaveChanges();

                    SanPhamHelper.DongBo(db, phanLoaiCu.SanPham);
                    db.SaveChanges();

                    TempData["ThongBao"] = "Đã cập nhật phân loại [" + phanLoaiCu.TenPhanLoai + "].";
                    return RedirectToAction("Index", new { maSanPham = phanLoaiCu.MaSanPham });
                }
            }

            ViewBag.SanPham = phanLoaiCu.SanPham;
            return View(phanLoai);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            var phanLoai = db.PhanLoaiSanPhams
                .Include(p => p.SanPham)
                .FirstOrDefault(p => p.MaPhanLoai == id);
            if (phanLoai == null)
            {
                return HttpNotFound();
            }

            int soPhanLoai = db.PhanLoaiSanPhams.Count(p => p.MaSanPham == phanLoai.MaSanPham);
            if (soPhanLoai <= 1)
            {
                TempData["ThongBao"] = "Không thể xóa phân loại cuối cùng của bánh. Mỗi bánh phải có ít nhất một phân loại.";
                return RedirectToAction("Index", new { maSanPham = phanLoai.MaSanPham });
            }

            if (db.ChiTietDonHangs.Any(c => c.MaPhanLoai == id))
            {
                TempData["ThongBao"] = "Không thể xóa phân loại đã có trong đơn hàng.";
                return RedirectToAction("Index", new { maSanPham = phanLoai.MaSanPham });
            }

            int maSanPham = phanLoai.MaSanPham;
            db.PhanLoaiSanPhams.Remove(phanLoai);
            db.SaveChanges();

            var sanPham = db.SanPhams.Find(maSanPham);
            SanPhamHelper.DongBo(db, sanPham);
            db.SaveChanges();

            TempData["ThongBao"] = "Đã xóa phân loại [" + phanLoai.TenPhanLoai + "].";
            return RedirectToAction("Index", new { maSanPham = maSanPham });
        }
    }
}