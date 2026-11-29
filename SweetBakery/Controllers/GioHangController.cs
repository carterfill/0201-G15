using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    public class GioHangController : Controller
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
            var gioHang = LayGioHang();
            var gioHangHopLe = new List<GioHangItem>();

            foreach (var item in gioHang)
            {
                var phanLoai = db.PhanLoaiSanPhams
                    .Include(p => p.SanPham)
                    .FirstOrDefault(p => p.MaPhanLoai == item.MaPhanLoai);

                if (phanLoai != null)
                {
                    dsMon.Add(new MonTrongGio { PhanLoai = phanLoai, SoLuong = item.SoLuong });
                    gioHangHopLe.Add(item);
                }
            }

            if (gioHangHopLe.Count != gioHang.Count)
            {
                Session["GioHang"] = gioHangHopLe;
            }
            return dsMon;
        }

        private decimal LayTamTinh()
        {
            decimal tamTinh = 0;
            foreach (var mon in LayDanhSachMon())
            {
                tamTinh += mon.ThanhTien;
            }
            return tamTinh;
        }

        public ActionResult Index()
        {
            var dsMon = LayDanhSachMon();
            var homNay = DateTime.Now;

            ViewBag.MaVoucher = Session["MaVoucher"] as string;
            ViewBag.TamTinh = LayTamTinh();
            ViewBag.DanhSachVoucher = db.MaGiamGias
                .Where(v => v.DangHoatDong
                    && v.SoLuong > 0
                    && v.NgayBatDau <= homNay
                    && v.NgayKetThuc >= homNay)
                .OrderBy(v => v.DonToiThieu)
                .Take(5)
                .ToList();

            return View(dsMon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Them(int? maPhanLoai, int? id, int soLuong = 1, bool muaNgay = false)
        {
            bool themTaiCho = Request.IsAjaxRequest() && !muaNgay;
            PhanLoaiSanPham phanLoai = null;
            if (maPhanLoai.HasValue)
            {
                phanLoai = db.PhanLoaiSanPhams
                    .Include(p => p.SanPham)
                    .FirstOrDefault(p => p.MaPhanLoai == maPhanLoai.Value);
            }
            else if (id.HasValue)
            {
                // Thẻ sản phẩm chỉ gửi mã sản phẩm, chọn phân loại còn hàng rẻ nhất.
                phanLoai = db.PhanLoaiSanPhams
                    .Include(p => p.SanPham)
                    .Where(p => p.MaSanPham == id.Value && p.SoLuongTon > 0)
                    .OrderBy(p => p.Gia)
                    .FirstOrDefault();

                if (phanLoai == null)
                {
                    phanLoai = db.PhanLoaiSanPhams
                        .Include(p => p.SanPham)
                        .Where(p => p.MaSanPham == id.Value)
                        .OrderBy(p => p.Gia)
                        .FirstOrDefault();
                }
            }

            if (phanLoai == null)
            {
                if (themTaiCho)
                {
                    return Json(new { thanhCong = false, thongBao = "Sản phẩm không còn tồn tại. Vui lòng tải lại trang để chọn sản phẩm khác." });
                }
                return HttpNotFound();
            }
            if (soLuong < 1)
            {
                soLuong = 1;
            }

            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(g => g.MaPhanLoai == phanLoai.MaPhanLoai);
            int soLuongHienTai = item != null ? item.SoLuong : 0;

            if (soLuongHienTai + soLuong > phanLoai.SoLuongTon)
            {
                var thongBaoHetHang = "Chỉ còn " + phanLoai.SoLuongTon + " phần [" + phanLoai.SanPham.TenSanPham + " - " + phanLoai.TenPhanLoai + "] trong kho!";
                if (themTaiCho)
                {
                    return Json(new { thanhCong = false, thongBao = thongBaoHetHang, soLuongGioHang = gioHang.Sum(g => g.SoLuong) });
                }
                TempData["ThongBao"] = thongBaoHetHang;
                return RedirectToAction("Index", "GioHang");
            }

            if (item != null)
            {
                item.SoLuong += soLuong;
            }
            else
            {
                gioHang.Add(new GioHangItem { MaPhanLoai = phanLoai.MaPhanLoai, SoLuong = soLuong });
            }

            var thongBaoThanhCong = "Đã thêm [" + phanLoai.SanPham.TenSanPham + " - " + phanLoai.TenPhanLoai + "] vào giỏ hàng! 🛒";
            if (themTaiCho)
            {
                return Json(new { thanhCong = true, thongBao = thongBaoThanhCong, soLuongGioHang = gioHang.Sum(g => g.SoLuong) });
            }
            TempData["ThongBao"] = thongBaoThanhCong;

            if (muaNgay)
            {
                return RedirectToAction("DatHang", "DonHang");
            }
            return RedirectToAction("Index", "GioHang");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhat(int maPhanLoai, int soLuong)
        {
            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(g => g.MaPhanLoai == maPhanLoai);
            var phanLoai = db.PhanLoaiSanPhams
                .Include(p => p.SanPham)
                .FirstOrDefault(p => p.MaPhanLoai == maPhanLoai);

            if (item != null && phanLoai != null)
            {
                if (soLuong < 1)
                {
                    soLuong = 1;
                }
                if (soLuong > 99)
                {
                    soLuong = 99;
                }
                if (soLuong > phanLoai.SoLuongTon)
                {
                    soLuong = phanLoai.SoLuongTon;
                    TempData["ThongBao"] = "Số lượng tồn của [" + phanLoai.SanPham.TenSanPham + "] chỉ còn " + phanLoai.SoLuongTon + "!";
                }
                item.SoLuong = soLuong;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(int maPhanLoai)
        {
            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(g => g.MaPhanLoai == maPhanLoai);
            if (item != null)
            {
                gioHang.Remove(item);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XoaTatCa()
        {
            LayGioHang().Clear();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApDungVoucher(string maVoucher)
        {
            var ma = (maVoucher ?? "").Trim().ToUpper();
            var tamTinh = LayTamTinh();

            if (tamTinh <= 0)
            {
                TempData["ThongBao"] = "Vui lòng chọn bánh vào giỏ trước khi áp dụng mã giảm giá.";
                return RedirectToAction("Index");
            }

            var voucher = db.MaGiamGias.FirstOrDefault(v => v.Code == ma);
            var ketQua = VoucherHelper.KiemTra(voucher, tamTinh, DateTime.Now);

            if (ketQua.HopLe)
            {
                Session["MaVoucher"] = voucher.Code;
                TempData["ThongBao"] = ketQua.ThongBao;
            }
            else
            {
                Session.Remove("MaVoucher");
                TempData["ThongBao"] = ketQua.ThongBao;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BoVoucher()
        {
            Session.Remove("MaVoucher");
            TempData["ThongBao"] = "Đã bỏ mã giảm giá.";
            return RedirectToAction("Index");
        }
    }
}