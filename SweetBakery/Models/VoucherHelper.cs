using System;

namespace SweetBakery.Models
{
    public class KetQuaVoucher
    {
        public bool HopLe { get; set; }
        public string ThongBao { get; set; }
        public decimal SoTienGiam { get; set; }
    }

    public static class VoucherHelper
    {
        public static KetQuaVoucher KiemTra(MaGiamGia voucher, decimal tamTinh, DateTime thoiDiem)
        {
            var ketQua = new KetQuaVoucher();
            if (voucher == null)
            {
                ketQua.ThongBao = "Mã giảm giá không tồn tại.";
                return ketQua;
            }
            if (!voucher.DangHoatDong)
            {
                ketQua.ThongBao = "Mã giảm giá đang tạm khóa.";
                return ketQua;
            }
            if (thoiDiem < voucher.NgayBatDau || thoiDiem > voucher.NgayKetThuc)
            {
                ketQua.ThongBao = "Mã giảm giá đã hết hạn sử dụng.";
                return ketQua;
            }
            if (voucher.SoLuong <= 0)
            {
                ketQua.ThongBao = "Mã giảm giá đã hết lượt sử dụng.";
                return ketQua;
            }
            if (tamTinh < voucher.DonToiThieu)
            {
                ketQua.ThongBao = "Đơn hàng tối thiểu " + voucher.DonToiThieu.ToString("N0") + " đ mới dùng được mã này.";
                return ketQua;
            }

            decimal soTienGiam;
            if (voucher.LoaiGiam == MaGiamGia.LoaiPhanTram)
            {
                soTienGiam = tamTinh * voucher.GiaTri / 100;
                if (voucher.GiamToiDa.HasValue && soTienGiam > voucher.GiamToiDa.Value)
                {
                    soTienGiam = voucher.GiamToiDa.Value;
                }
            }
            else
            {
                soTienGiam = voucher.GiaTri;
            }

            if (soTienGiam > tamTinh)
            {
                soTienGiam = tamTinh;
            }

            ketQua.HopLe = true;
            ketQua.SoTienGiam = soTienGiam;
            ketQua.ThongBao = "Áp dụng mã " + voucher.Code + " thành công, giảm " + soTienGiam.ToString("N0") + " đ.";
            return ketQua;
        }
    }
}