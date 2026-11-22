using System;

namespace SweetBakery.Models
{
    public static class TrangThaiVoucher
    {
        public static string Ten(MaGiamGia voucher)
        {
            if (!voucher.DangHoatDong)
            {
                return "Đã tạm khóa";
            }
            if (DateTime.Now < voucher.NgayBatDau)
            {
                return "Chưa đến ngày dùng";
            }
            if (DateTime.Now > voucher.NgayKetThuc)
            {
                return "Đã hết hạn";
            }
            if (voucher.SoLuong <= 0)
            {
                return "Đã hết lượt";
            }
            return "Đang hoạt động";
        }

        public static string Badge(MaGiamGia voucher)
        {
            if (!voucher.DangHoatDong)
            {
                return "badge-da-huy";
            }
            if (DateTime.Now < voucher.NgayBatDau || DateTime.Now > voucher.NgayKetThuc || voucher.SoLuong <= 0)
            {
                return "badge-cho-xac-nhan";
            }
            return "badge-da-giao";
        }
    }
}