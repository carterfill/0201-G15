using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using SweetBakery.Filters;
using SweetBakery.Models;

namespace SweetBakery.Controllers
{
    public class SanPhamController : Controller
    {
        private ShopDbContext db = new ShopDbContext();

        public ActionResult DanhSach(string tuKhoa, int? maDanhMuc, string khoangGia, string sapXep, int? trang)
        {
            var sanPhams = db.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                sanPhams = sanPhams.Where(s => s.TenSanPham.Contains(tuKhoa) || s.MoTa.Contains(tuKhoa));
            }

            if (maDanhMuc.HasValue)
            {
                sanPhams = sanPhams.Where(s => s.MaDanhMuc == maDanhMuc.Value);
            }

            if (khoangGia == "duoi-50")
            {
                sanPhams = sanPhams.Where(s => s.Gia < 50000);
            }
            else if (khoangGia == "50-150")
            {
                sanPhams = sanPhams.Where(s => s.Gia >= 50000 && s.Gia <= 150000);
            }
            else if (khoangGia == "tren-150")
            {
                sanPhams = sanPhams.Where(s => s.Gia > 150000);
            }

            if (sapXep == "gia-tang")
            {
                sanPhams = sanPhams.OrderBy(s => s.Gia);
            }
            else if (sapXep == "gia-giam")
            {
                sanPhams = sanPhams.OrderByDescending(s => s.Gia);
            }
            else if (sapXep == "ten-az")
            {
                sanPhams = sanPhams.OrderBy(s => s.TenSanPham);
            }
            else
            {
                sanPhams = sanPhams.OrderByDescending(s => s.DaBan);
            }

            int soLuongMoiTrang = 9;
            int tongSoSanPham = sanPhams.Count();
            int tongSoTrang = (int)Math.Ceiling((double)tongSoSanPham / soLuongMoiTrang);
            int trangHienTai = trang ?? 1;
            if (trangHienTai < 1)
            {
                trangHienTai = 1;
            }
            if (trangHienTai > tongSoTrang && tongSoTrang > 0)
            {
                trangHienTai = tongSoTrang;
            }

            var ketQua = sanPhams.Skip((trangHienTai - 1) * soLuongMoiTrang).Take(soLuongMoiTrang).ToList();

            ViewBag.DanhMucs = db.DanhMucs.OrderBy(d => d.MaDanhMuc).ToList();
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaDanhMuc = maDanhMuc;
            ViewBag.KhoangGia = khoangGia;
            ViewBag.SapXep = sapXep;
            ViewBag.TrangHienTai = trangHienTai;
            ViewBag.TongSoTrang = tongSoTrang;
            ViewBag.TongSoSanPham = tongSoSanPham;

            return View(ketQua);
        }

        public ActionResult ChiTiet(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            var sanPham = db.SanPhams
                .Include(s => s.DanhMuc)
                .Include(s => s.PhanLoais)
                .FirstOrDefault(s => s.MaSanPham == id.Value);

            if (sanPham == null)
            {
                return HttpNotFound();
            }

            DamBaoCoPhanLoai(sanPham);
            db.Entry(sanPham).Collection(s => s.PhanLoais).IsLoaded = false;
            db.Entry(sanPham).Collection(s => s.PhanLoais).Load();

            var dsDanhGia = db.DanhGias
                .Include(d => d.NguoiDung)
                .Where(d => d.MaSanPham == sanPham.MaSanPham && d.DaDuyet)
                .OrderByDescending(d => d.NgayDanhGia)
                .ToList();

            ViewBag.DsDanhGia = dsDanhGia;
            ViewBag.SaoTrungBinh = dsDanhGia.Count > 0 ? dsDanhGia.Average(d => d.Sao) : (double)sanPham.Sao;
            ViewBag.SoDanhGia = dsDanhGia.Count;

            if (Session["MaNguoiDung"] != null)
            {
                int maNguoiDung = (int)Session["MaNguoiDung"];
                ViewBag.DanhGiaCuaToi = db.DanhGias.FirstOrDefault(d =>
                    d.MaSanPham == sanPham.MaSanPham && d.MaNguoiDung == maNguoiDung);
                ViewBag.DaMuaSanPham = db.ChiTietDonHangs.Any(c =>
                    c.MaSanPham == sanPham.MaSanPham
                    && c.DonHang.MaNguoiDung == maNguoiDung
                    && c.DonHang.TrangThai == TrangThaiDonHang.DaGiao);
            }
            else
            {
                ViewBag.DanhGiaCuaToi = null;
                ViewBag.DaMuaSanPham = false;
            }

            var sanPhamLienQuan = db.SanPhams
                .Where(s => s.MaDanhMuc == sanPham.MaDanhMuc && s.MaSanPham != sanPham.MaSanPham)
                .OrderByDescending(s => s.DaBan)
                .Take(3)
                .ToList();
            if (sanPhamLienQuan.Count == 0)
            {
                sanPhamLienQuan = db.SanPhams
                    .Where(s => s.MaSanPham != sanPham.MaSanPham)
                    .OrderByDescending(s => s.DaBan)
                    .Take(3)
                    .ToList();
            }

            ViewBag.SanPhamLienQuan = sanPhamLienQuan;
            return View(sanPham);
        }

        [HttpPost]
        [QuyenKhach]
        [ValidateAntiForgeryToken]
        public ActionResult GuiDanhGia(int maSanPham, int sao, string noiDung)
        {
            var sanPham = db.SanPhams.Find(maSanPham);
            if (sanPham == null)
            {
                return HttpNotFound();
            }

            if (sao < 1 || sao > 5)
            {
                TempData["ThongBao"] = "Số sao đánh giá phải từ 1 đến 5.";
                return RedirectToAction("ChiTiet", new { id = maSanPham });
            }
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                TempData["ThongBao"] = "Vui lòng nhập nội dung đánh giá.";
                return RedirectToAction("ChiTiet", new { id = maSanPham });
            }
            if (noiDung.Trim().Length > 1000)
            {
                TempData["ThongBao"] = "Nội dung đánh giá không được dài quá 1.000 ký tự.";
                return RedirectToAction("ChiTiet", new { id = maSanPham });
            }

            int maNguoiDung = (int)Session["MaNguoiDung"];
            bool daMua = db.ChiTietDonHangs.Any(c =>
                c.MaSanPham == maSanPham
                && c.DonHang.MaNguoiDung == maNguoiDung
                && c.DonHang.TrangThai == TrangThaiDonHang.DaGiao);

            if (!daMua)
            {
                TempData["ThongBao"] = "Bạn chỉ có thể đánh giá sau khi đã nhận được bánh này.";
                return RedirectToAction("ChiTiet", new { id = maSanPham });
            }

            var danhGia = db.DanhGias.FirstOrDefault(d =>
                d.MaSanPham == maSanPham && d.MaNguoiDung == maNguoiDung);

            if (danhGia == null)
            {
                db.DanhGias.Add(new DanhGia
                {
                    MaSanPham = maSanPham,
                    MaNguoiDung = maNguoiDung,
                    Sao = sao,
                    NoiDung = noiDung.Trim(),
                    NgayDanhGia = DateTime.Now,
                    DaDuyet = false
                });
            }
            else
            {
                danhGia.Sao = sao;
                danhGia.NoiDung = noiDung.Trim();
                danhGia.NgayDanhGia = DateTime.Now;
                danhGia.DaDuyet = false;
            }

            db.SaveChanges();
            TempData["ThongBao"] = "Cảm ơn bạn đã đánh giá! Đánh giá sẽ hiển thị sau khi được duyệt.";
            return RedirectToAction("ChiTiet", new { id = maSanPham });
        }

        private void DamBaoCoPhanLoai(SanPham sanPham)
        {
            if (db.PhanLoaiSanPhams.Any(p => p.MaSanPham == sanPham.MaSanPham))
            {
                return;
            }

            db.PhanLoaiSanPhams.Add(new PhanLoaiSanPham
            {
                MaSanPham = sanPham.MaSanPham,
                SanPham = sanPham,
                TenPhanLoai = "Mặc định",
                Gia = sanPham.Gia,
                GiaGoc = sanPham.GiaGoc,
                SoLuongTon = sanPham.SoLuongTon,
                DaBan = sanPham.DaBan
            });
            db.SaveChanges();
        }
    }
}