using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenAdmin]
    public class QuanLyKhoHangController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index()
        {
            var dsPhanLoai = db.PhanLoaiSanPhams
                .Include(p => p.SanPham.DanhMuc)
                .OrderBy(p => p.SoLuongTon)
                .ToList();

            ViewBag.LichSuNhap = db.LichSuNhapKhoes
                .Include(l => l.PhanLoai.SanPham)
                .OrderByDescending(l => l.NgayNhap)
                .Take(10)
                .ToList();

            return View(dsPhanLoai);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NhapKho(int? maPhanLoai, int soLuong, string ghiChu)
        {
            if (maPhanLoai == null)
            {
                TempData["ThongBao"] = "Vui lòng chọn phân loại bánh cần nhập.";
                return RedirectToAction("Index");
            }
            if (soLuong <= 0 || soLuong > 10000)
            {
                TempData["ThongBao"] = "Số lượng nhập phải từ 1 đến 10.000.";
                return RedirectToAction("Index");
            }
            if (ghiChu != null && ghiChu.Length > 255)
            {
                TempData["ThongBao"] = "Ghi chú nhập kho không được dài quá 255 ký tự.";
                return RedirectToAction("Index");
            }

            var phanLoai = db.PhanLoaiSanPhams
                .Include(p => p.SanPham)
                .FirstOrDefault(p => p.MaPhanLoai == maPhanLoai.Value);

            if (phanLoai == null)
            {
                return HttpNotFound();
            }

            phanLoai.SoLuongTon += soLuong;
            db.LichSuNhapKhoes.Add(new LichSuNhapKho
            {
                MaPhanLoai = phanLoai.MaPhanLoai,
                SoLuong = soLuong,
                NgayNhap = DateTime.Now,
                GhiChu = ghiChu
            });
            db.SaveChanges();

            SanPhamHelper.DongBo(db, phanLoai.SanPham);
            db.SaveChanges();

            TempData["ThongBao"] = "Đã nhập thêm " + soLuong + " phần [" + phanLoai.SanPham.TenSanPham + " - " + phanLoai.TenPhanLoai + "].";
            return RedirectToAction("Index");
        }
    }
}