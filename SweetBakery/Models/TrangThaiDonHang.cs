namespace SweetBakery.Models
{
    public static class TrangThaiDonHang
    {
        public const int ChoXacNhan = 1;
        public const int DangLamBanh = 2;
        public const int DangGiao = 3;
        public const int DaGiao = 4;
        public const int DaHuy = 5;

        public static string Ten(int trangThai)
        {
            switch (trangThai)
            {
                case DangLamBanh: return "Đang làm bánh";
                case DangGiao: return "Đang giao hàng";
                case DaGiao: return "Đã giao hàng";
                case DaHuy: return "Đã hủy";
                default: return "Chờ xác nhận";
            }
        }

        public static string Badge(int trangThai)
        {
            switch (trangThai)
            {
                case DangLamBanh: return "badge-dang-lam";
                case DangGiao: return "badge-dang-giao";
                case DaGiao: return "badge-da-giao";
                case DaHuy: return "badge-da-huy";
                default: return "badge-cho-xac-nhan";
            }
        }

        public static bool DaKetThuc(int trangThai)
        {
            return trangThai == DaGiao || trangThai == DaHuy;
        }
    }
}