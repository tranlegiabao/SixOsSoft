using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Thông tin liên hệ, góp ý hoặc đặt lịch khám từ khách hàng.
    /// </summary>
    public class LienHe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [MaxLength(150)]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [MaxLength(25)]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = string.Empty;

        [MaxLength(150)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nội dung liên hệ")]
        [MaxLength(2000)]
        [Display(Name = "Nội dung")]
        public string NoiDung { get; set; } = string.Empty;

        [Display(Name = "Ngày gửi")]
        public DateTime NgayGui { get; set; } = DateTime.Now;

        [Display(Name = "Đã xử lý")]
        public bool DaXuLy { get; set; } = false;

        [MaxLength(500)]
        [Display(Name = "Ghi chú nội bộ")]
        public string? GhiChuNoiBo { get; set; }
    }
}
