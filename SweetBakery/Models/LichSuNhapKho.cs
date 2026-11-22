using System;
using System.ComponentModel.DataAnnotations;

namespace SweetBakery.Models
{
    public class LichSuNhapKho
    {
        [Key]
        public int MaLichSu { get; set; }

        public int MaPhanLoai { get; set; }

        public virtual PhanLoaiSanPham PhanLoai { get; set; }

        [Display(Name = "Số lượng nhập")]
        public int SoLuong { get; set; }

        [Display(Name = "Ngày nhập")]
        public DateTime NgayNhap { get; set; }

        [StringLength(255)]
        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; }
    }
}