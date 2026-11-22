using System;
using System.ComponentModel.DataAnnotations;

namespace SweetBakery.Models
{
    public class LienHe
    {
        public const string LoaiLienHe = "lien-he";
        public const string LoaiNhanTin = "nhap-tin";

        [Key]
        public int MaLienHe { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [StringLength(150)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(1000)]
        [Display(Name = "Nội dung")]
        public string NoiDung { get; set; }

        [StringLength(20)]
        [Display(Name = "Loại")]
        public string Loai { get; set; }

        [Display(Name = "Ngày gửi")]
        public DateTime NgayGui { get; set; }

        [Display(Name = "Đã xử lý")]
        public bool DaXuLy { get; set; }
    }
}