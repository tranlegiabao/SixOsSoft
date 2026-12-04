using System.ComponentModel.DataAnnotations;

namespace SixOsSoft.Models
{
    /// <summary>
    /// Nội dung cấu hình hiển thị trên Trang chủ.
    /// </summary>
    public class TrangChu
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề chính không được để trống")]
        [MaxLength(200)]
        [Display(Name = "Tiêu đề thương hiệu")]
        public string TieuDeChinh { get; set; } = "MINDLAB BẾN TRE";

        [Required(ErrorMessage = "Mô tả mở đầu không được để trống")]
        [Display(Name = "Mô tả mở đầu (Hero)")]
        public string MoTaHero { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "Điểm nổi bật 1")]
        public string DiemNoiBat1 { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "Điểm nổi bật 2")]
        public string DiemNoiBat2 { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "Điểm nổi bật 3")]
        public string DiemNoiBat3 { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "Điểm nổi bật 4")]
        public string DiemNoiBat4 { get; set; } = string.Empty;

        [MaxLength(300)]
        [Display(Name = "Ảnh Slide 1")]
        public string Slide1Anh { get; set; } = "/images/banner/hero-slide-1-tiep-don.jpg";

        [MaxLength(300)]
        [Display(Name = "Ảnh Slide 2")]
        public string Slide2Anh { get; set; } = "/images/banner/hero-slide-2-kham-benh.jpg";

        [MaxLength(300)]
        [Display(Name = "Ảnh Slide 3")]
        public string Slide3Anh { get; set; } = "/images/banner/hero-slide-3-xet-nghiem.jpg";

        [Required]
        [MaxLength(250)]
        [Display(Name = "Tiêu đề phần Giới thiệu ngắn")]
        public string TieuDeVeChungToi { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nội dung Giới thiệu ngắn")]
        public string NoiDungVeChungToi { get; set; } = string.Empty;

        [MaxLength(200)]
        [Display(Name = "Khẩu hiệu")]
        public string KhauHieu { get; set; } = "THẦY THUỐC CỦA MỌI NHÀ.";

        [MaxLength(300)]
        [Display(Name = "Ảnh minh họa Giới thiệu")]
        public string AnhVeChungToi { get; set; } = "/images/banner/kham-benh-cac-chuyen-khoa.png";

        [MaxLength(250)]
        [Display(Name = "Tiêu đề Tại sao chọn chúng tôi")]
        public string TieuDeTaiSaoChon { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "Mô tả Tại sao chọn chúng tôi")]
        public string MoTaTaiSaoChon { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "Số Hotline hiển thị")]
        public string Hotline { get; set; } = "0275 3812 659 – 0983 341 224";

        [MaxLength(200)]
        [Display(Name = "Lý do chọn 1")]
        public string LyDo1 { get; set; } = string.Empty;

        [MaxLength(200)]
        [Display(Name = "Lý do chọn 2")]
        public string LyDo2 { get; set; } = string.Empty;

        [MaxLength(200)]
        [Display(Name = "Lý do chọn 3")]
        public string LyDo3 { get; set; } = string.Empty;

        [MaxLength(200)]
        [Display(Name = "Lý do chọn 4")]
        public string LyDo4 { get; set; } = string.Empty;

        [MaxLength(300)]
        [Display(Name = "Thiết bị 1 - Ảnh")]
        public string ThietBi1Anh { get; set; } = "/images/thietbi/may-xet-nghiem-huyet-hoc.jpg";

        [MaxLength(200)]
        [Display(Name = "Thiết bị 1 - Tên")]
        public string ThietBi1Ten { get; set; } = "Máy xét nghiệm huyết học";

        [MaxLength(300)]
        [Display(Name = "Thiết bị 2 - Ảnh")]
        public string ThietBi2Anh { get; set; } = "/images/thietbi/may-xet-nghiem-sinh-hoa.jpg";

        [MaxLength(200)]
        [Display(Name = "Thiết bị 2 - Tên")]
        public string ThietBi2Ten { get; set; } = "Máy xét nghiệm sinh hóa";

        [MaxLength(300)]
        [Display(Name = "Thiết bị 3 - Ảnh")]
        public string ThietBi3Anh { get; set; } = "/images/thietbi/phong-xet-nghiem.jpg";

        [MaxLength(200)]
        [Display(Name = "Thiết bị 3 - Tên")]
        public string ThietBi3Ten { get; set; } = "Phòng xét nghiệm";

        [MaxLength(300)]
        [Display(Name = "Thiết bị 4 - Ảnh")]
        public string ThietBi4Anh { get; set; } = "/images/thietbi/may-xet-nghiem-mien-dich.jpg";

        [MaxLength(200)]
        [Display(Name = "Thiết bị 4 - Tên")]
        public string ThietBi4Ten { get; set; } = "Máy xét nghiệm miễn dịch";

        [Display(Name = "Ngày cập nhật")]
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    }
}
