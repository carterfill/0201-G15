using System;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenAdmin]
    public class QuanLyVoucherController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index(string tuKhoa, string trangThai)
        {
            var dsVoucher = db.MaGiamGias.AsQueryable();
            DateTime homNay = DateTime.Now;

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                dsVoucher = dsVoucher.Where(v => v.Code.Contains(tuKhoa) || v.TieuDe.Contains(tuKhoa));
            }

            if (trangThai == "active")
            {
                dsVoucher = dsVoucher.Where(v => v.DangHoatDong && v.SoLuong > 0 && v.NgayBatDau <= homNay && v.NgayKetThuc >= homNay);
            }
            else if (trangThai == "inactive")
            {
                dsVoucher = dsVoucher.Where(v => !v.DangHoatDong);
            }
            else if (trangThai == "expired")
            {
                dsVoucher = dsVoucher.Where(v => v.NgayKetThuc < homNay);
            }
            else if (trangThai == "out_of_stock")
            {
                dsVoucher = dsVoucher.Where(v => v.SoLuong <= 0);
            }

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TrangThaiLoc = trangThai;
            return View(dsVoucher.OrderByDescending(v => v.MaGiamGiaId).ToList());
        }

        public ActionResult Them()
        {
            return View(new MaGiamGia
            {
                LoaiGiam = MaGiamGia.LoaiSoTien,
                SoLuong = 100,
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddMonths(1),
                DangHoatDong = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(MaGiamGia voucher)
        {
            voucher.Code = (voucher.Code ?? "").Trim().ToUpper();
            ChuanHoaNgay(voucher);
            KiemTraVoucher(voucher, false);

            if (ModelState.IsValid)
            {
                db.MaGiamGias.Add(voucher);
                db.SaveChanges();
                TempData["ThongBao"] = "Đã thêm voucher [" + voucher.Code + "] thành công!";
                return RedirectToAction("Index");
            }
            return View(voucher);
        }

        public ActionResult Sua(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var voucher = db.MaGiamGias.Find(id.Value);
            if (voucher == null)
            {
                return HttpNotFound();
            }
            return View(voucher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(MaGiamGia voucher)
        {
            var voucherCu = db.MaGiamGias.Find(voucher.MaGiamGiaId);
            if (voucherCu == null)
            {
                return HttpNotFound();
            }

            voucher.Code = (voucher.Code ?? "").Trim().ToUpper();
            ChuanHoaNgay(voucher);
            KiemTraVoucher(voucher, true);

            if (ModelState.IsValid)
            {
                voucherCu.Code = voucher.Code;
                voucherCu.TieuDe = voucher.TieuDe;
                voucherCu.LoaiGiam = voucher.LoaiGiam;
                voucherCu.GiaTri = voucher.GiaTri;
                voucherCu.GiamToiDa = voucher.GiamToiDa;
                voucherCu.DonToiThieu = voucher.DonToiThieu;
                voucherCu.SoLuong = voucher.SoLuong;
                voucherCu.NgayBatDau = voucher.NgayBatDau;
                voucherCu.NgayKetThuc = voucher.NgayKetThuc;
                voucherCu.DangHoatDong = voucher.DangHoatDong;
                db.SaveChanges();

                TempData["ThongBao"] = "Đã cập nhật voucher [" + voucher.Code + "] thành công!";
                return RedirectToAction("Index");
            }
            return View(voucher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BatTat(int id)
        {
            var voucher = db.MaGiamGias.Find(id);
            if (voucher == null)
            {
                return HttpNotFound();
            }

            voucher.DangHoatDong = !voucher.DangHoatDong;
            db.SaveChanges();
            TempData["ThongBao"] = "Voucher [" + voucher.Code + "] đã " + (voucher.DangHoatDong ? "bật" : "tắt") + ".";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            var voucher = db.MaGiamGias.Find(id);
            if (voucher == null)
            {
                return HttpNotFound();
            }

            db.MaGiamGias.Remove(voucher);
            db.SaveChanges();
            TempData["ThongBao"] = "Đã xóa voucher [" + voucher.Code + "].";
            return RedirectToAction("Index");
        }

        private void ChuanHoaNgay(MaGiamGia voucher)
        {
            voucher.NgayBatDau = voucher.NgayBatDau.Date;
            voucher.NgayKetThuc = voucher.NgayKetThuc.Date.AddDays(1).AddSeconds(-1);
        }

        private void KiemTraVoucher(MaGiamGia voucher, bool dangSua)
        {
            if (string.IsNullOrEmpty(voucher.Code))
            {
                ModelState.AddModelError("Code", "Vui lòng nhập mã voucher.");
            }
            else if (db.MaGiamGias.Any(v => v.Code == voucher.Code && (!dangSua || v.MaGiamGiaId != voucher.MaGiamGiaId)))
            {
                ModelState.AddModelError("Code", "Mã voucher này đã tồn tại.");
            }

            if (voucher.LoaiGiam != MaGiamGia.LoaiSoTien && voucher.LoaiGiam != MaGiamGia.LoaiPhanTram)
            {
                ModelState.AddModelError("LoaiGiam", "Loại giảm giá không hợp lệ.");
            }
            if (voucher.LoaiGiam == MaGiamGia.LoaiPhanTram && voucher.GiaTri > 100)
            {
                ModelState.AddModelError("GiaTri", "Giảm theo phần trăm không được vượt quá 100%.");
            }
            if (voucher.NgayKetThuc < voucher.NgayBatDau)
            {
                ModelState.AddModelError("NgayKetThuc", "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");
            }
        }
    }
}