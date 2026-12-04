using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Thông tin bác sĩ và nhân sự y tế.
    /// </summary>
    public class BacSi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [MaxLength(150)]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chức danh không được để trống")]
        [MaxLength(100)]
        [Display(Name = "Chức danh / Học vị")]
        public string ChucDanh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Khoa/Phòng không được để trống")]
        [MaxLength(100)]
        [Display(Name = "Khoa / Phòng")]
        public string KhoaPhong { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "Số CCHN")]
        public string? SoCCHN { get; set; }

        [MaxLength(300)]
        [Display(Name = "Hình ảnh")]
        public string HinhAnh { get; set; } = "/images/doctor/doctor-default.png";

        [MaxLength(500)]
        [Display(Name = "Ghi chú / Chuyên môn")]
        public string? MoTa { get; set; }

        [Display(Name = "Thứ tự hiển thị")]
        public int ThuTu { get; set; } = 1;

        [Display(Name = "Hiển thị")]
        public bool HienThi { get; set; } = true;
    }
}
