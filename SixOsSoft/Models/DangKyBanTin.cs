using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Email đăng ký nhận bản tin y khoa và khuyến mãi.
    /// </summary>
    public class DangKyBanTin
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [MaxLength(150)]
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Ngày đăng ký")]
        public DateTime NgayDangKy { get; set; } = DateTime.Now;

        [Display(Name = "Đang hoạt động")]
        public bool TrangThai { get; set; } = true;
    }
}
