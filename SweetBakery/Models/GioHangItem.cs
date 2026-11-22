namespace SweetBakery.Models
{
    public class GioHangItem
    {
        public int MaPhanLoai { get; set; }
        public int SoLuong { get; set; }
    }

    public class MonTrongGio
    {
        public PhanLoaiSanPham PhanLoai { get; set; }
        public int SoLuong { get; set; }

        public SanPham SanPham
        {
            get { return PhanLoai.SanPham; }
        }

        public decimal ThanhTien
        {
            get { return PhanLoai.Gia * SoLuong; }
        }
    }
}