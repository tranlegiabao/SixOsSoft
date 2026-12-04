using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Tài khoản quản trị viên đăng nhập vào hệ thống /admin.
    /// </summary>
    public class TaiKhoanAdmin
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [MaxLength(50)]
        [Display(Name = "Tên đăng nhập")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string MatKhauHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = "Quản trị viên";

        [MaxLength(50)]
        public string VaiTro { get; set; } = "Admin";

        public bool DangHoatDong { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
