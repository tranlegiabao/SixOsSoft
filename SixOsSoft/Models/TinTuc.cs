using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Bài viết tin tức y khoa và hoạt động phòng khám.
    /// </summary>
    public class TinTuc
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [MaxLength(250)]
        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; } = string.Empty;

        [Required(ErrorMessage = "Slug không được để trống")]
        [MaxLength(250)]
        [Display(Name = "Đường dẫn (Slug)")]
        public string Slug { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "Tóm tắt")]
        public string? TomTat { get; set; }

        [Required(ErrorMessage = "Nội dung không được để trống")]
        [Display(Name = "Nội dung chi tiết")]
        public string NoiDung { get; set; } = string.Empty;

        [MaxLength(300)]
        [Display(Name = "Ảnh đại diện")]
        public string HinhAnh { get; set; } = "/images/banner/hero-slide-1-tiep-don.jpg";

        [MaxLength(100)]
        [Display(Name = "Danh mục")]
        public string DanhMuc { get; set; } = "Tin y khoa";

        [Display(Name = "Ngày đăng")]
        public DateTime NgayDang { get; set; } = DateTime.Now;

        [Display(Name = "Lượt xem")]
        public int LuotXem { get; set; } = 0;

        [Display(Name = "Hiển thị")]
        public bool HienThi { get; set; } = true;
    }
}
