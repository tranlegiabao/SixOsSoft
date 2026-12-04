using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Chuyên khoa khám chữa bệnh tại phòng khám.
    /// </summary>
    public class ChuyenKhoa
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên chuyên khoa không được để trống")]
        [MaxLength(150)]
        [Display(Name = "Tên chuyên khoa")]
        public string TenChuyenKhoa { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        [MaxLength(300)]
        [Display(Name = "Đường dẫn hình ảnh")]
        public string HinhAnh { get; set; } = "/images/icon/icon-khoa-noi-tong-quat.png";

        [Display(Name = "Thứ tự hiển thị")]
        public int ThuTu { get; set; } = 1;

        [Display(Name = "Hiển thị")]
        public bool HienThi { get; set; } = true;
    }
}
