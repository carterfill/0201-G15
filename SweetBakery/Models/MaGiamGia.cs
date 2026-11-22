using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SweetBakery.Models
{
    [Table("MaGiamGia")]
    public class MaGiamGia
    {
        public const string LoaiSoTien = "so-tien";
        public const string LoaiPhanTram = "phan-tram";

        [Key]
        public int MaGiamGiaId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã voucher")]
        [StringLength(50)]
        [Index("IX_MaGiamGia_Code", IsUnique = true)]
        [Display(Name = "Mã voucher")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(200)]
        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Loại giảm giá")]
        public string LoaiGiam { get; set; }

        [Range(0, 100000000, ErrorMessage = "Giá trị giảm không hợp lệ")]
        [Column(TypeName = "decimal")]
        [Display(Name = "Giá trị giảm")]
        public decimal GiaTri { get; set; }

        [Range(0, 100000000, ErrorMessage = "Giảm tối đa không hợp lệ")]
        [Column(TypeName = "decimal")]
        [Display(Name = "Giảm tối đa (chỉ dùng cho loại phần trăm)")]
        public decimal? GiamToiDa { get; set; }

        [Range(0, 100000000, ErrorMessage = "Đơn tối thiểu không hợp lệ")]
        [Column(TypeName = "decimal")]
        [Display(Name = "Đơn tối thiểu")]
        public decimal DonToiThieu { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượt dùng không hợp lệ")]
        [Display(Name = "Số lượt còn lại")]
        public int SoLuong { get; set; }

        [Display(Name = "Ngày bắt đầu")]
        [DataType(DataType.Date)]
        public DateTime NgayBatDau { get; set; }

        [Display(Name = "Ngày kết thúc")]
        [DataType(DataType.Date)]
        public DateTime NgayKetThuc { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool DangHoatDong { get; set; }
    }
}