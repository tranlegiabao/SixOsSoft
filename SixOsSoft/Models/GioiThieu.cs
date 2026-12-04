using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Nội dung trang Giới thiệu phòng khám.
    /// </summary>
    public class GioiThieu
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề trang không được để trống")]
        [MaxLength(200)]
        [Display(Name = "Tiêu đề trang")]
        public string TieuDeTrang { get; set; } = "MINDLAB BẾN TRE";

        [Required(ErrorMessage = "Tiêu đề mục Về chúng tôi không được để trống")]
        [MaxLength(200)]
        [Display(Name = "Tiêu đề mục Về chúng tôi")]
        public string TieuDeVeChungToi { get; set; } = "Về chúng tôi";

        [Required(ErrorMessage = "Nội dung đoạn 1 không được để trống")]
        [Display(Name = "Nội dung giới thiệu (Đoạn 1)")]
        public string NoiDungDoan1 { get; set; } = string.Empty;

        [Display(Name = "Nội dung giới thiệu (Đoạn 2)")]
        public string? NoiDungDoan2 { get; set; }

        [MaxLength(300)]
        [Display(Name = "Ảnh Slide 1")]
        public string Slide1Anh { get; set; } = "/images/banner/hero-slide-1-tiep-don.jpg";

        [MaxLength(300)]
        [Display(Name = "Ảnh Slide 2")]
        public string Slide2Anh { get; set; } = "/images/banner/hero-slide-2-kham-benh.jpg";

        [MaxLength(300)]
        [Display(Name = "Ảnh Slide 3")]
        public string Slide3Anh { get; set; } = "/images/banner/hero-slide-3-xet-nghiem.jpg";

        [MaxLength(200)]
        [Display(Name = "Tiêu đề mục Đội ngũ bác sĩ")]
        public string TieuDeDoiNgu { get; set; } = "Về đội ngũ bác sĩ và nhân sự";

        [Display(Name = "Nội dung mục Đội ngũ bác sĩ")]
        public string? NoiDungDoiNgu { get; set; }

        [Display(Name = "Ngày cập nhật")]
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    }
}
