using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenKhach]
    public class DonHangController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        private List<GioHangItem> LayGioHang()
        {
            var gioHang = Session["GioHang"] as List<GioHangItem>;
            if (gioHang == null)
            {
                gioHang = new List<GioHangItem>();
                Session["GioHang"] = gioHang;
            }
            return gioHang;
        }

        private List<MonTrongGio> LayDanhSachMon()
        {
            var dsMon = new List<MonTrongGio>();
            foreach (var item in LayGioHang())
            {
                var phanLoai = db.PhanLoaiSanPhams
                    .Include(p => p.SanPham)
                    .FirstOrDefault(p => p.MaPhanLoai == item.MaPhanLoai);

                if (phanLoai != null)
                {
                    dsMon.Add(new MonTrongGio { PhanLoai = phanLoai, SoLuong = item.SoLuong });
                }
            }
            return dsMon;
        }

        private decimal TinhTamTinh(List<MonTrongGio> dsMon)
        {
            decimal tamTinh = 0;
            foreach (var mon in dsMon)
            {
                tamTinh += mon.ThanhTien;
            }
            return tamTinh;
        }

        private decimal TinhPhiShip(decimal tamTinh)
        {
            return tamTinh >= 200000 ? 0 : 20000;
        }

        private MaGiamGia LayVoucherHopLe(decimal tamTinh, out decimal soTienGiam)
        {
            soTienGiam = 0;
            var ma = Session["MaVoucher"] as string;
            if (string.IsNullOrEmpty(ma))
            {
                return null;
            }

            var voucher = db.MaGiamGias.FirstOrDefault(v => v.Code == ma);
            var ketQua = VoucherHelper.KiemTra(voucher, tamTinh, DateTime.Now);
            if (!ketQua.HopLe)
            {
                Session.Remove("MaVoucher");
                return null;
            }

            soTienGiam = ketQua.SoTienGiam;
            return voucher;
        }

        public ActionResult DatHang()
        {
            var dsMon = LayDanhSachMon();
            if (dsMon.Count == 0)
            {
                TempData["ThongBao"] = "Giỏ hàng đang trống! Hãy chọn bánh trước khi đặt hàng.";
                return RedirectToAction("Index", "GioHang");
            }

            var nguoiDung = db.NguoiDungs.Find((int)Session["MaNguoiDung"]);
            decimal tamTinh = TinhTamTinh(dsMon);
            decimal phiShip = TinhPhiShip(tamTinh);
            decimal giamGia;
            var voucher = LayVoucherHopLe(tamTinh, out giamGia);

            ViewBag.TamTinh = tamTinh;
            ViewBag.PhiShip = phiShip;
            ViewBag.GiamGia = giamGia;
            ViewBag.MaVoucher = voucher != null ? voucher.Code : null;
            ViewBag.TongTien = tamTinh + phiShip - giamGia;
            ViewBag.DsMon = dsMon;
            ViewBag.PayOsEnabled = PayOsHelper.DaBat();
            return View(nguoiDung);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DatHang(string hoTenNguoiNhan, string soDienThoai, string diaChiGiao, string ghiChu, string phuongThuc)
        {
            var dsMon = LayDanhSachMon();
            if (dsMon.Count == 0)
            {
                TempData["ThongBao"] = "Giỏ hàng đang trống! Hãy chọn bánh trước khi đặt hàng.";
                return RedirectToAction("Index", "GioHang");
            }

            if (string.IsNullOrEmpty(hoTenNguoiNhan) || string.IsNullOrEmpty(diaChiGiao) || string.IsNullOrEmpty(soDienThoai))
            {
                TempData["ThongBao"] = "Vui lòng nhập đầy đủ họ tên, số điện thoại và địa chỉ nhận bánh!";
                return RedirectToAction("DatHang");
            }
            if (soDienThoai.Length != 10 || !soDienThoai.StartsWith("0") || !soDienThoai.All(char.IsDigit))
            {
                TempData["ThongBao"] = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.";
                return RedirectToAction("DatHang");
            }
            if (diaChiGiao.Length > 150)
            {
                TempData["ThongBao"] = "Địa chỉ nhận bánh không được dài quá 150 ký tự.";
                return RedirectToAction("DatHang");
            }
            if (hoTenNguoiNhan.Length > 100 || (ghiChu != null && ghiChu.Length > 500))
            {
                TempData["ThongBao"] = "Họ tên hoặc ghi chú quá dài, vui lòng rút ngắn lại.";
                return RedirectToAction("DatHang");
            }

            foreach (var mon in dsMon)
            {
                if (mon.PhanLoai.SoLuongTon < mon.SoLuong)
                {
                    TempData["ThongBao"] = "Số lượng [" + mon.SanPham.TenSanPham + " - " + mon.PhanLoai.TenPhanLoai + "] trong kho không đủ, chỉ còn " + mon.PhanLoai.SoLuongTon + " phần. Vui lòng kiểm tra lại giỏ hàng!";
                    return RedirectToAction("Index", "GioHang");
                }
            }

            decimal tamTinh = TinhTamTinh(dsMon);
            decimal phiShip = TinhPhiShip(tamTinh);
            decimal giamGia;
            var voucher = LayVoucherHopLe(tamTinh, out giamGia);

            string tenPhuongThuc = "Tiền mặt khi nhận bánh (COD)";
            string trangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan;
            bool dungPayOs = false;

            if (phuongThuc == "PAYOS")
            {
                if (!PayOsHelper.DaBat())
                {
                    TempData["ThongBao"] = "PayOS chưa được cấu hình, vui lòng chọn phương thức khác.";
                    return RedirectToAction("DatHang");
                }

                tenPhuongThuc = "PayOS (QR Ngân hàng)";
                trangThaiThanhToan = TrangThaiThanhToan.ChoXacNhan;
                dungPayOs = true;
            }
            else if (phuongThuc == "QR")
            {
                tenPhuongThuc = "Chuyển khoản QR Ngân hàng";
                trangThaiThanhToan = TrangThaiThanhToan.ChoXacNhan;
            }

            var donHang = new DonHang
            {
                MaNguoiDung = (int)Session["MaNguoiDung"],
                NgayDat = DateTime.Now,
                HoTenNguoiNhan = hoTenNguoiNhan,
                SoDienThoai = soDienThoai,
                DiaChiGiao = diaChiGiao,
                GhiChu = ghiChu,
                MaVoucher = voucher != null ? voucher.Code : null,
                PhuongThucThanhToan = tenPhuongThuc,
                TrangThaiThanhToan = trangThaiThanhToan,
                TrangThai = TrangThaiDonHang.ChoXacNhan,
                PhiShip = phiShip,
                GiamGia = giamGia,
                TongTien = tamTinh + phiShip - giamGia
            };

            foreach (var mon in dsMon)
            {
                mon.PhanLoai.SoLuongTon -= mon.SoLuong;
                mon.PhanLoai.DaBan += mon.SoLuong;
                SanPhamHelper.DongBo(db, mon.SanPham);

                donHang.ChiTietDonHangs.Add(new ChiTietDonHang
                {
                    MaSanPham = mon.SanPham.MaSanPham,
                    MaPhanLoai = mon.PhanLoai.MaPhanLoai,
                    TenSanPham = mon.SanPham.TenSanPham,
                    TenPhanLoai = mon.PhanLoai.TenPhanLoai,
                    Gia = mon.PhanLoai.Gia,
                    HinhAnh = mon.SanPham.HinhAnh,
                    SoLuong = mon.SoLuong,
                    ThanhTien = mon.ThanhTien
                });
            }

            if (voucher != null)
            {
                voucher.SoLuong -= 1;
            }

            db.DonHangs.Add(donHang);
            db.SaveChanges();

            Session["GioHang"] = null;
            Session.Remove("MaVoucher");

            if (dungPayOs)
            {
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
                    db.SaveChanges();

                    TempData["ThongBao"] = "Đơn hàng #SB-" + donHang.MaDonHang + " đã tạo. Đang chuyển sang PayOS...";
                    return Redirect(ketQua.CheckoutUrl);
                }

                donHang.TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan;
                db.SaveChanges();
                TempData["ThongBao"] = "Đơn hàng #SB-" + donHang.MaDonHang + " đã tạo nhưng chưa tạo được link PayOS: " + ketQua.ThongBao;
                return RedirectToAction("XacNhan", new { id = donHang.MaDonHang });
            }

            TempData["ThongBao"] = "Đặt hàng thành công! Mã đơn của bạn là #SB-" + donHang.MaDonHang;
            return RedirectToAction("XacNhan", new { id = donHang.MaDonHang });
        }

        public ActionResult XacNhan(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var donHang = db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id.Value);

            if (donHang == null || !CoQuyenXem(donHang))
            {
                return HttpNotFound();
            }
            return View(donHang);
        }

        public ActionResult LichSu()
        {
            int maNguoiDung = (int)Session["MaNguoiDung"];
            var dsDonHang = db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .Where(d => d.MaNguoiDung == maNguoiDung)
                .OrderByDescending(d => d.NgayDat)
                .ToList();
            return View(dsDonHang);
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

            if (donHang == null || !CoQuyenXem(donHang))
            {
                return HttpNotFound();
            }
            return View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> HuyDon(int id)
        {
            var donHang = db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null || donHang.MaNguoiDung != (int)Session["MaNguoiDung"])
            {
                return HttpNotFound();
            }
            if (donHang.TrangThai != TrangThaiDonHang.ChoXacNhan)
            {
                TempData["ThongBao"] = "Chỉ có thể hủy đơn đang chờ xác nhận.";
                return RedirectToAction("LichSu");
            }

            string ghiChuHuyLink = "";
            if (donHang.PhuongThucThanhToan != null
                && donHang.PhuongThucThanhToan.Contains("PayOS")
                && donHang.TrangThaiThanhToan != TrangThaiThanhToan.DaThanhToan
                && (donHang.PayOsOrderCode > 0 || !string.IsNullOrEmpty(donHang.CheckoutUrl)))
            {
                long maPayOs = donHang.PayOsOrderCode > 0 ? donHang.PayOsOrderCode : donHang.MaDonHang;
                var ketQua = await PayOsHelper.HuyLinkAsync(maPayOs, "Khách hủy đơn");
                if (!ketQua.ThanhCong)
                {
                    ghiChuHuyLink = " Lưu ý: " + ketQua.ThongBao;
                }
            }

            HoanKhoVaVoucher(db, donHang);
            donHang.TrangThai = TrangThaiDonHang.DaHuy;
            if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan)
            {
                donHang.TrangThaiThanhToan = TrangThaiThanhToan.DaHoanTien;
            }
            else if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.ChoXacNhan)
            {
                donHang.TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan;
            }
            db.SaveChanges();

            TempData["ThongBao"] = "Đã hủy đơn #SB-" + donHang.MaDonHang + " thành công." + ghiChuHuyLink;
            return RedirectToAction("LichSu");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MuaLai(int id)
        {
            var donHang = db.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefault(d => d.MaDonHang == id);

            if (donHang == null || donHang.MaNguoiDung != (int)Session["MaNguoiDung"])
            {
                return HttpNotFound();
            }

            var gioHang = LayGioHang();
            var monKhongCon = new List<string>();

            foreach (var chiTiet in donHang.ChiTietDonHangs)
            {
                var phanLoai = db.PhanLoaiSanPhams
                    .Include(p => p.SanPham)
                    .FirstOrDefault(p => p.MaPhanLoai == chiTiet.MaPhanLoai);

                if (phanLoai == null)
                {
                    phanLoai = db.PhanLoaiSanPhams
                        .Include(p => p.SanPham)
                        .Where(p => p.MaSanPham == chiTiet.MaSanPham)
                        .OrderBy(p => p.Gia)
                        .FirstOrDefault();
                }

                if (phanLoai == null || phanLoai.SoLuongTon <= 0)
                {
                    monKhongCon.Add(chiTiet.TenSanPham + " - " + chiTiet.TenPhanLoai);
                    continue;
                }

                var item = gioHang.FirstOrDefault(g => g.MaPhanLoai == phanLoai.MaPhanLoai);
                int soLuongHienTai = item != null ? item.SoLuong : 0;
                int soLuongThem = Math.Min(chiTiet.SoLuong, phanLoai.SoLuongTon - soLuongHienTai);

                if (soLuongThem <= 0)
                {
                    monKhongCon.Add(chiTiet.TenSanPham + " - " + chiTiet.TenPhanLoai);
                    continue;
                }

                if (item != null)
                {
                    item.SoLuong += soLuongThem;
                }
                else
                {
                    gioHang.Add(new GioHangItem { MaPhanLoai = phanLoai.MaPhanLoai, SoLuong = soLuongThem });
                }
            }

            if (monKhongCon.Count > 0)
            {
                TempData["ThongBao"] = "Đã thêm lại bánh còn hàng vào giỏ. Một số món tạm hết: " + string.Join(", ", monKhongCon);
            }
            else
            {
                TempData["ThongBao"] = "Đã thêm lại toàn bộ bánh của đơn #SB-" + donHang.MaDonHang + " vào giỏ.";
            }

            return RedirectToAction("Index", "GioHang");
        }

        private bool CoQuyenXem(DonHang donHang)
        {
            return donHang.MaNguoiDung == (int)Session["MaNguoiDung"]
                || Session["VaiTro"] as string == "admin";
        }

        // Dùng chung cho khách hủy đơn và Admin hủy đơn.
        public static void HoanKhoVaVoucher(ShopDbContext db, DonHang donHang)
        {
            foreach (var chiTiet in donHang.ChiTietDonHangs)
            {
                var phanLoai = db.PhanLoaiSanPhams
                    .Include(p => p.SanPham)
                    .FirstOrDefault(p => p.MaPhanLoai == chiTiet.MaPhanLoai);

                if (phanLoai == null)
                {
                    phanLoai = db.PhanLoaiSanPhams
                        .Include(p => p.SanPham)
                        .Where(p => p.MaSanPham == chiTiet.MaSanPham)
                        .OrderBy(p => p.Gia)
                        .FirstOrDefault();
                }

                if (phanLoai != null)
                {
                    phanLoai.SoLuongTon += chiTiet.SoLuong;
                    phanLoai.DaBan = Math.Max(0, phanLoai.DaBan - chiTiet.SoLuong);
                    SanPhamHelper.DongBo(db, phanLoai.SanPham);
                }
            }

            if (!string.IsNullOrEmpty(donHang.MaVoucher))
            {
                var voucher = db.MaGiamGias.FirstOrDefault(v => v.Code == donHang.MaVoucher);
                if (voucher != null)
                {
                    voucher.SoLuong += 1;
                }
            }
        }
    }
}