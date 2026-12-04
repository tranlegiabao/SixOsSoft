using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Dịch vụ y tế cung cấp tại phòng khám.
    /// </summary>
    public class DichVu
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên dịch vụ không được để trống")]
        [MaxLength(200)]
        [Display(Name = "Tên dịch vụ")]
        public string TenDichVu { get; set; } = string.Empty;

        [MaxLength(1000)]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        [MaxLength(100)]
        [Display(Name = "Giá tham khảo")]
        public string? GiaThamKhao { get; set; }

        [MaxLength(300)]
        [Display(Name = "Ảnh banner dịch vụ")]
        public string HinhAnh { get; set; } = "/images/banner/kham-benh-cac-chuyen-khoa.png";

        [MaxLength(300)]
        [Display(Name = "Icon dịch vụ")]
        public string IconAnh { get; set; } = "/images/icon/icon-ong-nghe.png";

        [Display(Name = "Thứ tự hiển thị")]
        public int ThuTu { get; set; } = 1;

        [Display(Name = "Hiển thị")]
        public bool HienThi { get; set; } = true;
    }
}
