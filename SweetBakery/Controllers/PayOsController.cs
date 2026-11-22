using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    public class PayOsController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        [QuyenKhach]
        public async Task<ActionResult> Return(int? maDonHang, long? orderCode)
        {
            var donHang = TimDonHang(maDonHang, orderCode);
            if (donHang == null || !CoQuyenXem(donHang))
            {
                return HttpNotFound();
            }

            await CapNhatTuPayOs(donHang, true);
            return RedirectToAction("XacNhan", "DonHang", new { id = donHang.MaDonHang });
        }

        [QuyenKhach]
        public ActionResult Cancel(int? maDonHang, long? orderCode)
        {
            var donHang = TimDonHang(maDonHang, orderCode);
            if (donHang == null || !CoQuyenXem(donHang))
            {
                return HttpNotFound();
            }

            if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan)
            {
                TempData["ThongBao"] = "Đơn hàng đã thanh toán, không thể hủy tại trang PayOS. Vui lòng liên hệ tiệm để được hỗ trợ.";
            }
            else
            {
                donHang.TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan;
                donHang.CheckoutUrl = null;
                db.SaveChanges();
                TempData["ThongBao"] = "Bạn đã hủy thanh toán PayOS. Đơn hàng vẫn được giữ, bạn có thể tạo lại mã thanh toán.";
            }

            return RedirectToAction("XacNhan", "DonHang", new { id = donHang.MaDonHang });
        }

        // PayOS gọi từ Internet: kiểm tra chữ ký thay cho anti-forgery.
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Webhook()
        {
            string rawBody;
            Request.InputStream.Position = 0;
            using (var reader = new StreamReader(Request.InputStream, Encoding.UTF8))
            {
                rawBody = reader.ReadToEnd();
            }

            var ketQua = PayOsHelper.XuLyWebhook(rawBody);
            if (!ketQua.HopLe)
            {
                Response.StatusCode = 400;
                return Json(new { code = "01", desc = ketQua.ThongBao });
            }

            var donHang = db.DonHangs
                .FirstOrDefault(d => d.PayOsOrderCode == ketQua.OrderCode);
            if (donHang == null)
            {
                donHang = db.DonHangs
                    .FirstOrDefault(d => (long)d.MaDonHang == ketQua.OrderCode);
            }

            // Webhook thử của PayOS có thể dùng orderCode mẫu.
            if (donHang == null)
            {
                return Json(new { code = "00", desc = "success" });
            }

            if (!ketQua.ThanhCong)
            {
                if (donHang.TrangThaiThanhToan != TrangThaiThanhToan.DaThanhToan)
                {
                    donHang.TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan;
                    donHang.CheckoutUrl = null;
                    db.SaveChanges();
                }
                return Json(new { code = "00", desc = "success" });
            }

            bool daCapNhat = PayOsHelper.DanhDauDaThanhToan(db, donHang, ketQua.Amount, ketQua.Reference, ketQua.PaymentLinkId);
            if (!daCapNhat)
            {
                Response.StatusCode = 400;
                return Json(new { code = "02", desc = "Số tiền thanh toán không khớp đơn hàng." });
            }

            return Json(new { code = "00", desc = "success" });
        }

        [HttpPost]
        [QuyenKhach]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> KiemTraThanhToan(int id)
        {
            var donHang = db.DonHangs.Find(id);
            if (donHang == null || !CoQuyenXem(donHang))
            {
                return HttpNotFound();
            }

            await CapNhatTuPayOs(donHang, false);
            return RedirectToAction("XacNhan", "DonHang", new { id = donHang.MaDonHang });
        }

        [HttpPost]
        [QuyenKhach]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> TaoLaiLink(int id)
        {
            var donHang = db.DonHangs.Find(id);
            if (donHang == null || !CoQuyenXem(donHang))
            {
                return HttpNotFound();
            }

            if (donHang.PhuongThucThanhToan == null || !donHang.PhuongThucThanhToan.Contains("PayOS"))
            {
                TempData["ThongBao"] = "Đơn hàng này không dùng PayOS.";
                return RedirectToAction("XacNhan", "DonHang", new { id });
            }
            if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan)
            {
                TempData["ThongBao"] = "Đơn hàng đã thanh toán, không cần tạo lại link.";
                return RedirectToAction("XacNhan", "DonHang", new { id });
            }
            if (!string.IsNullOrEmpty(donHang.CheckoutUrl))
            {
                return Redirect(donHang.CheckoutUrl);
            }

            long orderCode = PayOsHelper.TaoOrderCode(donHang.MaDonHang);
            string returnUrl = PayOsUrlHelper.TaoReturnUrl(Url, Request, donHang.MaDonHang);
            string cancelUrl = PayOsUrlHelper.TaoCancelUrl(Url, Request, donHang.MaDonHang);
            var ketQua = await PayOsHelper.TaoLinkThanhToanAsync(donHang, orderCode, returnUrl, cancelUrl);

            if (ketQua.ThanhCong)
            {
                donHang.PayOsOrderCode = orderCode;
                donHang.PaymentLinkId = ketQua.PaymentLinkId;
                donHang.CheckoutUrl = ketQua.CheckoutUrl;
                donHang.QrCode = ketQua.QrCode;
                donHang.TrangThaiThanhToan = TrangThaiThanhToan.ChoXacNhan;
                db.SaveChanges();
                return Redirect(ketQua.CheckoutUrl);
            }

            TempData["ThongBao"] = "Chưa tạo lại được link PayOS: " + ketQua.ThongBao;
            return RedirectToAction("XacNhan", "DonHang", new { id });
        }

        [HttpPost]
        [QuyenAdmin]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmWebhook()
        {
            string webhookUrl = PayOsUrlHelper.TaoWebhookUrl(Url, Request);

            Uri uri;
            if (!Uri.TryCreate(webhookUrl, UriKind.Absolute, out uri)
                || uri.Scheme != "https"
                || uri.IsLoopback)
            {
                TempData["ThongBao"] = "Cần cấu hình PayOsPublicBaseUrl là URL HTTPS public (ngrok/CloudFlare/host thật) thì PayOS mới gọi được webhook.";
                return RedirectToAction("Index", "QuanLyDashboard");
            }

            var ketQua = await PayOsHelper.XacNhanWebhookAsync(webhookUrl);
            TempData["ThongBao"] = ketQua.ThongBao;
            return RedirectToAction("Index", "QuanLyDashboard");
        }

        private async Task CapNhatTuPayOs(DonHang donHang, bool tuReturnUrl)
        {
            if (donHang.PhuongThucThanhToan == null || !donHang.PhuongThucThanhToan.Contains("PayOS"))
            {
                TempData["ThongBao"] = "Đơn hàng này không dùng PayOS.";
                return;
            }
            if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan)
            {
                TempData["ThongBao"] = "Đơn hàng đã được thanh toán.";
                return;
            }

            long orderCode = donHang.PayOsOrderCode > 0 ? donHang.PayOsOrderCode : donHang.MaDonHang;
            var ketQua = await PayOsHelper.LayTrangThaiAsync(orderCode);

            if (ketQua.ThanhCong && ketQua.DaThanhToan)
            {
                bool daCapNhat = PayOsHelper.DanhDauDaThanhToan(db, donHang, ketQua.Amount, ketQua.Reference, ketQua.PaymentLinkId);
                TempData["ThongBao"] = daCapNhat
                    ? "PayOS đã xác nhận thanh toán cho đơn #SB-" + donHang.MaDonHang + "."
                    : "PayOS báo đã thanh toán nhưng số tiền không khớp đơn hàng. Vui lòng liên hệ tiệm.";
                return;
            }

            if (ketQua.TrangThai == "CANCELLED" || ketQua.TrangThai == "EXPIRED")
            {
                donHang.TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan;
                donHang.CheckoutUrl = null;
                db.SaveChanges();
            }

            TempData["ThongBao"] = ketQua.ThongBao + (tuReturnUrl ? " Bạn có thể bấm Kiểm tra thanh toán." : "");
        }

        private DonHang TimDonHang(int? maDonHang, long? orderCode)
        {
            if (maDonHang.HasValue)
            {
                return db.DonHangs.FirstOrDefault(d => d.MaDonHang == maDonHang.Value);
            }
            if (orderCode.HasValue)
            {
                return db.DonHangs.FirstOrDefault(d => d.PayOsOrderCode == orderCode.Value)
                    ?? db.DonHangs.FirstOrDefault(d => (long)d.MaDonHang == orderCode.Value);
            }
            return null;
        }

        private bool CoQuyenXem(DonHang donHang)
        {
            return donHang.MaNguoiDung == (int)Session["MaNguoiDung"]
                || Session["VaiTro"] as string == "admin";
        }
    }
}