using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SweetBakery.Models
{
    public class PhanLoaiSanPham
    {
        [Key]
        public int MaPhanLoai { get; set; }

        public int MaSanPham { get; set; }

        public virtual SanPham SanPham { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên phân loại")]
        [StringLength(100)]
        [Display(Name = "Tên phân loại / kích cỡ")]
        public string TenPhanLoai { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá bán")]
        [Range(1000, 100000000, ErrorMessage = "Giá bán phải từ 1.000 đ đến 100.000.000 đ")]
        [Column(TypeName = "decimal")]
        [Display(Name = "Giá bán")]
        public decimal Gia { get; set; }

        [Range(0, 100000000, ErrorMessage = "Giá gốc không hợp lệ")]
        [Column(TypeName = "decimal")]
        [Display(Name = "Giá gốc")]
        public decimal? GiaGoc { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn không hợp lệ")]
        [Display(Name = "Số lượng tồn")]
        public int SoLuongTon { get; set; }

        [Display(Name = "Đã bán")]
        public int DaBan { get; set; }
    }
}