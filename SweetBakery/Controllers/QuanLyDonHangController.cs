using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenAdmin]
    public class QuanLyDonHangController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index(string tuKhoa, int? trangThai, string trangThaiThanhToan, DateTime? tuNgay, DateTime? denNgay, int? trang)
        {
            var donHangs = db.DonHangs.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                int maDon = 0;
                bool laMaDon = int.TryParse(tuKhoa.Replace("#SB-", "").Replace("SB-", "").Replace("#", ""), out maDon);

                donHangs = donHangs.Where(d =>
                    d.HoTenNguoiNhan.Contains(tuKhoa)
                    || d.SoDienThoai.Contains(tuKhoa)
                    || (laMaDon && d.MaDonHang == maDon));
            }

            if (trangThai.HasValue && trangThai.Value >= 1 && trangThai.Value <= 5)
            {
                donHangs = donHangs.Where(d => d.TrangThai == trangThai.Value);
            }

            if (!string.IsNullOrEmpty(trangThaiThanhToan))
            {
                donHangs = donHangs.Where(d => d.TrangThaiThanhToan == trangThaiThanhToan);
            }

            if (tuNgay.HasValue)
            {
                var ngayBatDau = tuNgay.Value.Date;
                donHangs = donHangs.Where(d => d.NgayDat >= ngayBatDau);
            }
            if (denNgay.HasValue)
            {
                var ngaySau = denNgay.Value.Date.AddDays(1);
                donHangs = donHangs.Where(d => d.NgayDat < ngaySau);
            }

            int soLuongMoiTrang = 15;
            int tongSoDon = donHangs.Count();
            int tongSoTrang = (int)Math.Ceiling((double)tongSoDon / soLuongMoiTrang);
            int trangHienTai = trang ?? 1;
            if (trangHienTai < 1)
            {
                trangHienTai = 1;
            }
            if (trangHienTai > tongSoTrang && tongSoTrang > 0)
            {
                trangHienTai = tongSoTrang;
            }

            var ketQua = donHangs
                .OrderByDescending(d => d.NgayDat)
                .Skip((trangHienTai - 1) * soLuongMoiTrang)
                .Take(soLuongMoiTrang)
                .ToList();

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TrangThaiLoc = trangThai;
            ViewBag.TrangThaiThanhToanLoc = trangThaiThanhToan;
            ViewBag.TuNgay = tuNgay;
            ViewBag.DenNgay = denNgay;
            ViewBag.TrangHienTai = trangHienTai;
            ViewBag.TongSoTrang = tongSoTrang;
            ViewBag.TongSoDon = tongSoDon;
            ViewBag.DemChoXacNhan = db.DonHangs.Count(d => d.TrangThai == TrangThaiDonHang.ChoXacNhan);
            return View(ketQua);
        }

        public ActionResult ChiTiet(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var donHang = db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Include(d => d.NguoiDung)
                .FirstOrDefault(d => d.MaDonHang == id.Value);

            if (donHang == null)
            {
                return HttpNotFound();
            }
            return View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CapNhatTrangThai(int id, int trangThai, string trangThaiThanhToan)
        {
            var donHang = db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            if (trangThai < TrangThaiDonHang.ChoXacNhan || trangThai > TrangThaiDonHang.DaHuy)
            {
                TempData["ThongBao"] = "Trạng thái đơn hàng không hợp lệ.";
                return RedirectToAction("ChiTiet", new { id });
            }

            bool daKetThuc = TrangThaiDonHang.DaKetThuc(donHang.TrangThai);
            if (daKetThuc && trangThai != donHang.TrangThai)
            {
                TempData["ThongBao"] = "Đơn đã giao hoặc đã hủy thì không thể đổi trạng thái nữa.";
                return RedirectToAction("ChiTiet", new { id });
            }

            string ghiChuHuyLink = "";
            bool huyLinkPayOs = trangThai == TrangThaiDonHang.DaHuy
                && donHang.PhuongThucThanhToan != null
                && donHang.PhuongThucThanhToan.Contains("PayOS")
                && donHang.TrangThaiThanhToan != TrangThaiThanhToan.DaThanhToan
                && (donHang.PayOsOrderCode > 0 || !string.IsNullOrEmpty(donHang.CheckoutUrl));

            if (!daKetThuc && trangThai != donHang.TrangThai)
            {
                if (trangThai == TrangThaiDonHang.DaHuy)
                {
                    if (huyLinkPayOs)
                    {
                        long maPayOs = donHang.PayOsOrderCode > 0 ? donHang.PayOsOrderCode : donHang.MaDonHang;
                        var ketQuaHuy = await PayOsHelper.HuyLinkAsync(maPayOs, "Admin hủy đơn");
                        if (!ketQuaHuy.ThanhCong)
                        {
                            ghiChuHuyLink = " Lưu ý: " + ketQuaHuy.ThongBao;
                        }
                    }
                    DonHangController.HoanKhoVaVoucher(db, donHang);
                }
                else if (trangThai != donHang.TrangThai + 1)
                {
                    TempData["ThongBao"] = "Chỉ được chuyển trạng thái theo từng bước: Chờ xác nhận → Làm bánh → Giao hàng → Hoàn tất.";
                    return RedirectToAction("ChiTiet", new { id });
                }
                donHang.TrangThai = trangThai;
            }

            if (LaTrangThaiThanhToanHopLe(trangThaiThanhToan))
            {
                donHang.TrangThaiThanhToan = trangThaiThanhToan;
            }

            if (donHang.TrangThai == TrangThaiDonHang.DaGiao
                && donHang.PhuongThucThanhToan != null
                && donHang.PhuongThucThanhToan.Contains("COD")
                && donHang.TrangThaiThanhToan == TrangThaiThanhToan.ChuaThanhToan)
            {
                donHang.TrangThaiThanhToan = TrangThaiThanhToan.DaThanhToan;
            }

            if (donHang.TrangThai == TrangThaiDonHang.DaHuy)
            {
                if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan)
                {
                    donHang.TrangThaiThanhToan = TrangThaiThanhToan.DaHoanTien;
                }
                else if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.ChoXacNhan)
                {
                    donHang.TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan;
                }
            }

            db.SaveChanges();
            TempData["ThongBao"] = "Đã cập nhật đơn #SB-" + donHang.MaDonHang + "." + ghiChuHuyLink;
            return RedirectToAction("ChiTiet", new { id = donHang.MaDonHang });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> KiemTraPayOs(int id)
        {
            var donHang = db.DonHangs.Find(id);
            if (donHang == null)
            {
                return HttpNotFound();
            }
            if (donHang.PhuongThucThanhToan == null || !donHang.PhuongThucThanhToan.Contains("PayOS"))
            {
                TempData["ThongBao"] = "Đơn hàng này không dùng PayOS.";
                return RedirectToAction("ChiTiet", new { id });
            }
            if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan)
            {
                TempData["ThongBao"] = "Đơn hàng đã được thanh toán.";
                return RedirectToAction("ChiTiet", new { id });
            }

            long orderCode = donHang.PayOsOrderCode > 0 ? donHang.PayOsOrderCode : donHang.MaDonHang;
            var ketQua = await PayOsHelper.LayTrangThaiAsync(orderCode);

            if (ketQua.ThanhCong && ketQua.DaThanhToan)
            {
                bool daCapNhat = PayOsHelper.DanhDauDaThanhToan(db, donHang, ketQua.Amount, ketQua.Reference, ketQua.PaymentLinkId);
                TempData["ThongBao"] = daCapNhat
                    ? "PayOS đã xác nhận thanh toán cho đơn #SB-" + donHang.MaDonHang + "."
                    : "PayOS báo đã thanh toán nhưng số tiền không khớp đơn hàng.";
            }
            else
            {
                if (ketQua.TrangThai == "CANCELLED" || ketQua.TrangThai == "EXPIRED")
                {
                    donHang.TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan;
                    donHang.CheckoutUrl = null;
                    db.SaveChanges();
                }
                TempData["ThongBao"] = ketQua.ThongBao;
            }

            return RedirectToAction("ChiTiet", new { id });
        }

        private bool LaTrangThaiThanhToanHopLe(string trangThai)
        {
            return trangThai == TrangThaiThanhToan.ChuaThanhToan
                || trangThai == TrangThaiThanhToan.ChoXacNhan
                || trangThai == TrangThaiThanhToan.DaThanhToan
                || trangThai == TrangThaiThanhToan.DaHoanTien;
        }
    }
}