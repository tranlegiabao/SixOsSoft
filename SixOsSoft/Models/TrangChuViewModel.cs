namespace SixOsSoft.Models
{
    /// <summary>
    /// ViewModel tổng hợp dữ liệu động cho Trang chủ.
    /// </summary>
    public class TrangChuViewModel
    {
        public TrangChu CauHinh { get; set; } = new();
        public List<ChuyenKhoa> ChuyenKhoas { get; set; } = new();
        public List<DichVu> DichVus { get; set; } = new();
        public List<BacSi> BacSis { get; set; } = new();
        public List<TinTuc> TinTucs { get; set; } = new();
    }
}
