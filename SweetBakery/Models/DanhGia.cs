using System;
using System.ComponentModel.DataAnnotations;

namespace SweetBakery.Models
{
    public class DanhGia
    {
        [Key]
        public int MaDanhGia { get; set; }

        public int MaSanPham { get; set; }

        public virtual SanPham SanPham { get; set; }

        public int MaNguoiDung { get; set; }

        public virtual NguoiDung NguoiDung { get; set; }

        [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5")]
        [Display(Name = "Số sao")]
        public int Sao { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá")]
        [StringLength(1000)]
        [Display(Name = "Nội dung")]
        public string NoiDung { get; set; }

        [Display(Name = "Ngày đánh giá")]
        public DateTime NgayDanhGia { get; set; }

        [Display(Name = "Đã duyệt")]
        public bool DaDuyet { get; set; }
    }
}