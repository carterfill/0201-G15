using System;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    [QuyenAdmin]
    public class QuanLyDashboardController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult Index()
        {
            DateTime homNay = DateTime.Today;
            DateTime dauThang = new DateTime(homNay.Year, homNay.Month, 1);

            ViewBag.TongSanPham = db.SanPhams.Count();
            ViewBag.TongKhachHang = db.NguoiDungs.Count(n => n.VaiTro == "khach");
            ViewBag.TongDonHang = db.DonHangs.Count();
            ViewBag.DonChoXacNhan = db.DonHangs.Count(d => d.TrangThai == TrangThaiDonHang.ChoXacNhan);

            ViewBag.DoanhThu = db.DonHangs
                .Where(d => d.TrangThai == TrangThaiDonHang.DaGiao)
                .Select(d => (decimal?)d.TongTien)
                .Sum() ?? 0;

            ViewBag.DoanhThuHomNay = db.DonHangs
                .Where(d => d.TrangThai == TrangThaiDonHang.DaGiao && d.NgayDat >= homNay)
                .Select(d => (decimal?)d.TongTien)
                .Sum() ?? 0;

            ViewBag.DoanhThuThangNay = db.DonHangs
                .Where(d => d.TrangThai == TrangThaiDonHang.DaGiao && d.NgayDat >= dauThang)
                .Select(d => (decimal?)d.TongTien)
                .Sum() ?? 0;

            ViewBag.DonMoiNhat = db.DonHangs
                .Include(d => d.NguoiDung)
                .OrderByDescending(d => d.NgayDat)
                .Take(5)
                .ToList();

            ViewBag.SapHet = db.PhanLoaiSanPhams
                .Include(p => p.SanPham)
                .Where(p => p.SoLuongTon <= 5)
                .OrderBy(p => p.SoLuongTon)
                .Take(8)
                .ToList();

            ViewBag.BanChay = db.SanPhams
                .OrderByDescending(s => s.DaBan)
                .Take(5)
                .ToList();

            ViewBag.PayOsEnabled = PayOsHelper.DaBat();
            string gocPayOs = ConfigurationManager.AppSettings["PayOsPublicBaseUrl"];
            ViewBag.PayOsWebhookUrl = string.IsNullOrWhiteSpace(gocPayOs)
                ? null
                : gocPayOs.Trim().TrimEnd('/') + Url.Action("Webhook", "PayOs");

            return View();
        }
    }
}