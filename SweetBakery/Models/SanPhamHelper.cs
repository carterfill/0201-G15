using System.Collections.Generic;
using System.Linq;

namespace SweetBakery.Models
{
    public static class SanPhamHelper
    {
        // Giá và tồn hiển thị của sản phẩm luôn lấy theo các phân loại đang có.
        public static void DongBo(ShopDbContext db, SanPham sanPham)
        {
            if (sanPham == null)
            {
                return;
            }

            var dsPhanLoai = db.PhanLoaiSanPhams
                .Where(p => p.MaSanPham == sanPham.MaSanPham)
                .ToList();

            if (dsPhanLoai.Count == 0)
            {
                return;
            }

            var phanLoaiReNhat = dsPhanLoai.OrderBy(p => p.Gia).First();
            sanPham.Gia = phanLoaiReNhat.Gia;
            sanPham.GiaGoc = phanLoaiReNhat.GiaGoc;
            sanPham.SoLuongTon = dsPhanLoai.Sum(p => p.SoLuongTon);
            sanPham.DaBan = dsPhanLoai.Sum(p => p.DaBan);
        }

        public static List<PhanLoaiSanPham> LayPhanLoai(ShopDbContext db, int maSanPham)
        {
            return db.PhanLoaiSanPhams
                .Where(p => p.MaSanPham == maSanPham)
                .OrderBy(p => p.Gia)
                .ToList();
        }
    }
}