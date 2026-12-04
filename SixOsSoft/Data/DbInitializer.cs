using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Models;

namespace SixOsSoft.Data
{
    /// <summary>
    /// Khởi tạo database và dữ liệu mẫu ban đầu khi ứng dụng chạy lần đầu.
    /// </summary>
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Đảm bảo bảng TrangChus và GioiThieus được tạo nếu DB đã tồn tại từ trước
            context.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'dbo.TrangChus', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TrangChus] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [TieuDeChinh] NVARCHAR(200) NOT NULL,
        [MoTaHero] NVARCHAR(MAX) NOT NULL,
        [DiemNoiBat1] NVARCHAR(500) NOT NULL,
        [DiemNoiBat2] NVARCHAR(500) NOT NULL,
        [DiemNoiBat3] NVARCHAR(500) NOT NULL,
        [DiemNoiBat4] NVARCHAR(500) NOT NULL,
        [Slide1Anh] NVARCHAR(300) NOT NULL,
        [Slide2Anh] NVARCHAR(300) NOT NULL,
        [Slide3Anh] NVARCHAR(300) NOT NULL,
        [TieuDeVeChungToi] NVARCHAR(250) NOT NULL,
        [NoiDungVeChungToi] NVARCHAR(MAX) NOT NULL,
        [KhauHieu] NVARCHAR(200) NOT NULL,
        [AnhVeChungToi] NVARCHAR(300) NOT NULL,
        [TieuDeTaiSaoChon] NVARCHAR(250) NOT NULL,
        [MoTaTaiSaoChon] NVARCHAR(500) NOT NULL,
        [Hotline] NVARCHAR(100) NOT NULL,
        [LyDo1] NVARCHAR(200) NOT NULL,
        [LyDo2] NVARCHAR(200) NOT NULL,
        [LyDo3] NVARCHAR(200) NOT NULL,
        [LyDo4] NVARCHAR(200) NOT NULL,
        [ThietBi1Anh] NVARCHAR(300) NOT NULL,
        [ThietBi1Ten] NVARCHAR(200) NOT NULL,
        [ThietBi2Anh] NVARCHAR(300) NOT NULL,
        [ThietBi2Ten] NVARCHAR(200) NOT NULL,
        [ThietBi3Anh] NVARCHAR(300) NOT NULL,
        [ThietBi3Ten] NVARCHAR(200) NOT NULL,
        [ThietBi4Anh] NVARCHAR(300) NOT NULL,
        [ThietBi4Ten] NVARCHAR(200) NOT NULL,
        [NgayCapNhat] DATETIME2 NOT NULL
    );
END

IF OBJECT_ID(N'dbo.GioiThieus', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[GioiThieus] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [TieuDeTrang] NVARCHAR(200) NOT NULL,
        [TieuDeVeChungToi] NVARCHAR(200) NOT NULL,
        [NoiDungDoan1] NVARCHAR(MAX) NOT NULL,
        [NoiDungDoan2] NVARCHAR(MAX) NULL,
        [Slide1Anh] NVARCHAR(300) NOT NULL,
        [Slide2Anh] NVARCHAR(300) NOT NULL,
        [Slide3Anh] NVARCHAR(300) NOT NULL,
        [TieuDeDoiNgu] NVARCHAR(200) NOT NULL,
        [NoiDungDoiNgu] NVARCHAR(MAX) NULL,
        [NgayCapNhat] DATETIME2 NOT NULL
    );
END

IF OBJECT_ID(N'dbo.TaiKhoanAdmins', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TaiKhoanAdmins] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [TenDangNhap] NVARCHAR(50) NOT NULL,
        [MatKhauHash] NVARCHAR(300) NOT NULL,
        [HoTen] NVARCHAR(150) NOT NULL,
        [VaiTro] NVARCHAR(50) NOT NULL,
        [DangHoatDong] BIT NOT NULL,
        [NgayTao] DATETIME2 NOT NULL
    );
    CREATE UNIQUE INDEX [IX_TaiKhoanAdmins_TenDangNhap] ON [dbo].[TaiKhoanAdmins] ([TenDangNhap]);
END");

            if (!context.TaiKhoanAdmins.Any())
            {
                var admin = new TaiKhoanAdmin
                {
                    TenDangNhap = "admin",
                    HoTen = "Quản trị viên MINDLAB",
                    VaiTro = "Admin",
                    DangHoatDong = true,
                    NgayTao = DateTime.Now
                };
                var hasher = new PasswordHasher<TaiKhoanAdmin>();
                admin.MatKhauHash = hasher.HashPassword(admin, "admin123");
                context.TaiKhoanAdmins.Add(admin);
                context.SaveChanges();
            }

            if (!context.TrangChus.Any())
            {
                context.TrangChus.Add(new TrangChu
                {
                    TieuDeChinh = "MINDLAB BẾN TRE",
                    MoTaHero = "Cơ Sở MINDLAB BẾN TRE (Phòng Khám & Xét Nghiệm 224) tự hào là điểm tựa chăm sóc sức khỏe tin cậy của người dân Bến Tre. Với phương châm “Vì sức khỏe cộng đồng – Tận tâm – Chuẩn xác – Hiệu quả”, chúng tôi không ngừng nâng cao chất lượng dịch vụ y tế toàn diện với mức chi phí minh bạch, hợp lý nhất.",
                    DiemNoiBat1 = "Đội ngũ bác sĩ chuyên môn cao: Các bác sĩ giàu kinh nghiệm, từng công tác tại các bệnh viện lớn, đào tạo chuyên sâu chính quy từ các trường Đại học Y Dược uy tín hàng đầu.",
                    DiemNoiBat2 = "Xét nghiệm kỹ thuật cao & Tầm soát toàn diện: Hệ thống máy xét nghiệm sinh hóa, miễn dịch, huyết học tự động hiện đại, hỗ trợ tầm soát bệnh lý, cho kết quả nhanh chóng và chuẩn xác tuyệt đối.",
                    DiemNoiBat3 = "Nhà thuốc đạt chuẩn GPP: Cung ứng đầy đủ các loại thuốc chất lượng cao, nguồn gốc rõ ràng, giá niêm yết công khai, có dược sĩ tư vấn sử dụng thuốc an toàn, đúng phác đồ.",
                    DiemNoiBat4 = "Dịch vụ tận tâm – Thủ tục nhanh gọn: Quy trình tiếp đón ân cần, không gian sạch sẽ thoáng mát, phục vụ từ 08:00 – 17:00 (Thứ 2 – Thứ 7, Chủ Nhật và ngày Lễ nghỉ).",
                    Slide1Anh = "/images/banner/hero-slide-1-tiep-don.jpg",
                    Slide2Anh = "/images/banner/hero-slide-2-kham-benh.jpg",
                    Slide3Anh = "/images/banner/hero-slide-3-xet-nghiem.jpg",
                    TieuDeVeChungToi = "Dẫn Đầu Dịch Vụ Chăm Sóc Sức Khỏe",
                    NoiDungVeChungToi = "Với phương châm hoạt động vì sức khỏe cộng đồng, đem lại dịch vụ tốt nhất cho quý khách hàng với mức chi phí hợp lý nhất, Cơ Sở MINDLAB Bến Tre luôn không ngừng phấn đấu và cải thiện chất lượng dịch vụ từng ngày. Sức khỏe, sự yên tâm và hài lòng của khách hàng là thước đo chính xác nhất cho chất lượng của Cơ Sở MINDLAB BẾN TRE.",
                    KhauHieu = "THẦY THUỐC CỦA MỌI NHÀ.",
                    AnhVeChungToi = "/images/banner/kham-benh-cac-chuyen-khoa.png",
                    TieuDeTaiSaoChon = "Tại Sao Bạn Nên Chọn MINDLAB BẾN TRE?",
                    MoTaTaiSaoChon = "Với phương châm \"Vì sức khỏe cộng đồng\", chúng tôi cam kết sẽ mang lại những trải nghiệm tốt nhất!",
                    Hotline = "0275 3812 659 – 0983 341 224",
                    LyDo1 = "Bác Sĩ Chuyên Khoa Nhiều Kinh Nghiệm",
                    LyDo2 = "Dịch Vụ Tốt - An Toàn – Hiệu Quả",
                    LyDo3 = "Địa Chỉ Khám Chữa Bệnh Uy Tín, Tin Cậy",
                    LyDo4 = "Luôn Tạo Điều Kiện Và Mức Chi Phí Hợp Lý",
                    ThietBi1Anh = "/images/thietbi/may-xet-nghiem-huyet-hoc.jpg",
                    ThietBi1Ten = "Máy xét nghiệm huyết học",
                    ThietBi2Anh = "/images/thietbi/may-xet-nghiem-sinh-hoa.jpg",
                    ThietBi2Ten = "Máy xét nghiệm sinh hóa",
                    ThietBi3Anh = "/images/thietbi/phong-xet-nghiem.jpg",
                    ThietBi3Ten = "Phòng xét nghiệm",
                    ThietBi4Anh = "/images/thietbi/may-xet-nghiem-mien-dich.jpg",
                    ThietBi4Ten = "Máy xét nghiệm miễn dịch",
                    NgayCapNhat = DateTime.Now
                });
                context.SaveChanges();
            }

            if (!context.GioiThieus.Any())
            {
                context.GioiThieus.Add(new GioiThieu
                {
                    TieuDeTrang = "MINDLAB BẾN TRE",
                    TieuDeVeChungToi = "Về chúng tôi",
                    NoiDungDoan1 = "Cơ Sở MINDLAB BẾN TRE thành lập tháng 07/2010 với sự cố gắng không ngừng nghỉ, sự quyết tâm, đoàn kết và tâm huyết với nghề của tập thể y bác sĩ của phòng khám, Cơ Sở MINDLAB Bến Tre đã ngày càng phát triển lớn mạnh và đạt được nhiều thành công trong công cuộc chăm sóc sức khỏe của người dân trên địa bàn tỉnh Bến Tre nói riêng và Quý bệnh nhân ở các vùng lân cận. Với phương châm hoạt động vì sức khỏe cộng đồng, đem lại dịch vụ tốt nhất cho quý khách hàng với mức chi phí hợp lý nhất, Cơ Sở MINDLAB Bến Tre luôn không ngừng phấn đấu và cải thiện chất lượng dịch vụ từng ngày. Sức khỏe, sự yên tâm và hài lòng của khách hàng là thước đo chính xác nhất cho chất lượng của Cơ Sở MINDLAB BẾN TRE.",
                    NoiDungDoan2 = "Phòng khám được đầu tư cơ sở vật chất khang trang, các khoa/phòng chuyên môn được bố trí khoa học, cùng hệ thống trang thiết bị y tế hiện đại hỗ trợ chẩn đoán và điều trị nhanh chóng, chính xác. Phòng khám đã được Sở Y tế Tỉnh Bến Tre cấp phép Khám sức khỏe định kỳ cho các Doanh nghiệp, Khám sức khỏe lái xe, Đảm bảo y tế cho các cơ quan, Khám Bảo hiểm y tế và các dịch vụ y tế kỹ thuật cao. Các chuyên khoa mũi nhọn như: Khám chữa bệnh Nội tổng hợp, Xét nghiệm kỹ thuật cao và Nhà thuốc đạt chuẩn GPP.",
                    Slide1Anh = "/images/banner/hero-slide-1-tiep-don.jpg",
                    Slide2Anh = "/images/banner/hero-slide-2-kham-benh.jpg",
                    Slide3Anh = "/images/banner/hero-slide-3-xet-nghiem.jpg",
                    TieuDeDoiNgu = "Về đội ngũ bác sĩ và nhân sự",
                    NoiDungDoiNgu = "Đội ngũ y bác sĩ đang làm việc tại phòng khám là những bác sĩ trưởng khoa tại các bệnh viện lớn có nhiều năm kinh nghiệm, được đào tạo tại các trường đại học y dược uy tín và đội ngũ nhân viên y tế nhanh nhẹn, tận tụy, có tinh thần trách nhiệm cao, Cơ Sở MINDLAB Bến Tre cung cấp các dịch vụ chăm sóc sức khỏe chất lượng cao cho nhân dân, đảm bảo về quyền lợi, hưởng dịch vụ y tế an toàn, tiện ích.",
                    NgayCapNhat = DateTime.Now
                });
                context.SaveChanges();
            }

            if (!context.ChuyenKhoas.Any())
            {
                context.ChuyenKhoas.AddRange(
                    new ChuyenKhoa
                    {
                        TenChuyenKhoa = "Nội tổng quát",
                        MoTa = "Khám, chẩn đoán và điều trị các bệnh lý nội khoa tổng quát, tim mạch, hô hấp, tiêu hóa và bệnh mạn tính.",
                        HinhAnh = "/images/icon/icon-khoa-noi-tong-quat.png",
                        ThuTu = 1,
                        HienThi = true
                    },
                    new ChuyenKhoa
                    {
                        TenChuyenKhoa = "Ngoại khoa",
                        MoTa = "Thăm khám, tư vấn và xử lý các bệnh lý ngoại khoa, chăm sóc vết thương và tiểu phẫu an toàn.",
                        HinhAnh = "/images/icon/icon-khoa-ngoai.png",
                        ThuTu = 2,
                        HienThi = true
                    },
                    new ChuyenKhoa
                    {
                        TenChuyenKhoa = "Nhà thuốc GPP",
                        MoTa = "Cung ứng thuốc đạt chuẩn GPP với nguồn gốc rõ ràng, giá niêm yết công khai và dược sĩ tư vấn tận tâm.",
                        HinhAnh = "/images/icon/icon-ong-nghiem1.png",
                        ThuTu = 3,
                        HienThi = true
                    },
                    new ChuyenKhoa
                    {
                        TenChuyenKhoa = "Xét nghiệm",
                        MoTa = "Hệ thống xét nghiệm sinh hóa, miễn dịch, huyết học tự động hiện đại, trả kết quả nhanh và chuẩn xác.",
                        HinhAnh = "/images/icon/icon-xet-nghiem.png",
                        ThuTu = 4,
                        HienThi = true
                    }
                );
                context.SaveChanges();
            }

            if (!context.DichVus.Any())
            {
                context.DichVus.AddRange(
                    new DichVu
                    {
                        TenDichVu = "Khám bệnh các chuyên khoa",
                        MoTa = "Thăm khám lâm sàng, tư vấn phác đồ điều trị và theo dõi sức khỏe toàn diện cùng đội ngũ bác sĩ nhiều kinh nghiệm.",
                        GiaThamKhao = "Theo bảng giá niêm yết tại phòng khám",
                        HinhAnh = "/images/banner/kham-benh-cac-chuyen-khoa.png",
                        IconAnh = "/images/icon/icon-ong-nghe.png",
                        ThuTu = 1,
                        HienThi = true
                    },
                    new DichVu
                    {
                        TenDichVu = "Xét nghiệm",
                        MoTa = "Thực hiện đầy đủ các xét nghiệm huyết học, sinh hóa, miễn dịch, tầm soát sớm bệnh lý với trang thiết bị tự động hiện đại.",
                        GiaThamKhao = "Minh bạch theo từng danh mục xét nghiệm",
                        HinhAnh = "/images/banner/xet-nghiem.png",
                        IconAnh = "/images/icon/icon-xet-nghiem1.png",
                        ThuTu = 2,
                        HienThi = true
                    }
                );
                context.SaveChanges();
            }

            if (!context.BacSis.Any())
            {
                context.BacSis.AddRange(
                    new BacSi { HoTen = "Trần Thị Thanh", ChucDanh = "Bác sĩ. CKI", KhoaPhong = "Nội tổng hợp", SoCCHN = "000240/BTR-CCHN", HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 1, HienThi = true },
                    new BacSi { HoTen = "Trần Thị Mỹ Nhơn", ChucDanh = "Bác sĩ. CKI", KhoaPhong = "Nội tổng hợp", SoCCHN = null, HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 2, HienThi = true },
                    new BacSi { HoTen = "Nguyễn Anh Thư", ChucDanh = "Y sĩ đa khoa", KhoaPhong = "Nội tổng hợp", SoCCHN = null, HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 3, HienThi = true },
                    new BacSi { HoTen = "Nguyễn Thị Phượng Hằng", ChucDanh = "Y sĩ đa khoa", KhoaPhong = "Nội tổng hợp", SoCCHN = null, HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 4, HienThi = true },
                    new BacSi { HoTen = "Phạm Ngọc Hân", ChucDanh = "Điều dưỡng Trung học", KhoaPhong = "Nội tổng hợp", SoCCHN = null, HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 5, HienThi = true },
                    new BacSi { HoTen = "Hà Thị Phương Châu", ChucDanh = "Thạc sĩ. Cử nhân", KhoaPhong = "Xét nghiệm", SoCCHN = "000644/BTRE-CCHN", HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 6, HienThi = true },
                    new BacSi { HoTen = "Phạm Ngọc Hân", ChucDanh = "Cử nhân Đại học", KhoaPhong = "Xét nghiệm", SoCCHN = "0005555/BTR-CCHN", HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 7, HienThi = true },
                    new BacSi { HoTen = "Lý Thành Minh Hiếu", ChucDanh = "Cử nhân Đại học", KhoaPhong = "Xét nghiệm", SoCCHN = null, HinhAnh = "/images/doctor/doctor-default1.png", ThuTu = 8, HienThi = true },
                    new BacSi { HoTen = "Nguyễn Thị Kiều Loan", ChucDanh = "Cử nhân cao đẳng", KhoaPhong = "Xét nghiệm", SoCCHN = "002476/VL-GPN", HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 9, HienThi = true },
                    new BacSi { HoTen = "Cao Thị Mỹ Diệu", ChucDanh = "Dược sĩ Đại học", KhoaPhong = "Nhà thuốc", SoCCHN = "59313/BTR-CCHND", HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 10, HienThi = true },
                    new BacSi { HoTen = "Nguyễn Thị Phượng Hằng", ChucDanh = "Dược sĩ Cao đẳng", KhoaPhong = "Nhà thuốc", SoCCHN = "19519/CCHN-D-SYT-BTR", HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 11, HienThi = true },
                    new BacSi { HoTen = "Huỳnh Triệu Vy", ChucDanh = "Dược sĩ Cao đẳng", KhoaPhong = "Nhà thuốc", SoCCHN = null, HinhAnh = "/images/doctor/doctor-default.png", ThuTu = 12, HienThi = true }
                );
                context.SaveChanges();
            }

            if (!context.TinTucs.Any())
            {
                context.TinTucs.AddRange(
                    new TinTuc
                    {
                        TieuDe = "Tầm soát sức khỏe định kỳ với hệ thống xét nghiệm tự động tại MINDLAB Bến Tre",
                        Slug = "tam-soat-suc-khoe-dinh-ky-xet-nghiem-tu-dong",
                        TomTat = "Khám sức khỏe và xét nghiệm định kỳ giúp phát hiện sớm các yếu tố nguy cơ tim mạch, tiểu đường, rối loạn mỡ máu và chức năng gan thận.",
                        NoiDung = "<p>Khám sức khỏe định kỳ là biện pháp chủ động và hiệu quả nhất giúp bảo vệ sức khỏe lâu dài cho bản thân và gia đình.</p><p>Tại <strong>Cơ Sở MINDLAB BẾN TRE</strong>, hệ thống máy xét nghiệm huyết học, sinh hóa và miễn dịch tự động giúp trả kết quả nhanh chóng, chính xác với sự tư vấn trực tiếp từ đội ngũ bác sĩ chuyên khoa.</p><ul><li>Xét nghiệm công thức máu toàn phần</li><li>Đánh giá chức năng gan, thận, đường huyết, mỡ máu</li><li>Tầm soát các chỉ số miễn dịch chuyên sâu</li></ul>",
                        HinhAnh = "/images/thietbi/phong-xet-nghiem.jpg",
                        DanhMuc = "Tin y khoa",
                        NgayDang = DateTime.Now.AddDays(-10),
                        LuotXem = 128,
                        HienThi = true
                    },
                    new TinTuc
                    {
                        TieuDe = "Quy trình tiếp đón và lấy mẫu xét nghiệm chuẩn xác, nhanh gọn",
                        Slug = "quy-trinh-tiep-don-va-lay-mau-xet-nghiem",
                        TomTat = "Tìm hiểu quy trình tiếp đón tận tâm, lấy mẫu an toàn và trả kết quả đúng hẹn tại Cơ Sở MINDLAB BẾN TRE.",
                        NoiDung = "<p>Nhằm mang lại trải nghiệm thuận tiện và tiết kiệm thời gian tối đa cho quý khách hàng, Cơ Sở MINDLAB BẾN TRE áp dụng quy trình tiếp đón – lấy mẫu – trả kết quả khép kín, khoa học.</p><p>Quý khách được hướng dẫn chu đáo ngay từ khâu đăng ký, đảm bảo vô khuẩn tuyệt đối khi lấy mẫu và được bác sĩ giải thích rõ ràng từng chỉ số sau khi có kết quả.</p>",
                        HinhAnh = "/images/banner/hero-slide-1-tiep-don.jpg",
                        DanhMuc = "Hoạt động phòng khám",
                        NgayDang = DateTime.Now.AddDays(-6),
                        LuotXem = 94,
                        HienThi = true
                    },
                    new TinTuc
                    {
                        TieuDe = "Lưu ý quan trọng trước khi đi xét nghiệm máu vào buổi sáng",
                        Slug = "luu-y-truoc-khi-di-xet-nghiem-mau",
                        TomTat = "Nhịn ăn 8–12 tiếng, uống đủ nước lọc và tránh chất kích thích giúp kết quả xét nghiệm đường huyết và mỡ máu chính xác nhất.",
                        NoiDung = "<p>Để kết quả xét nghiệm phản ánh trung thực tình trạng sức khỏe, khách hàng nên lưu ý một số điểm quan trọng trước khi lấy mẫu:</p><ol><li>Nhịn ăn từ 8 đến 12 giờ trước khi làm xét nghiệm đường huyết hoặc bộ mỡ máu.</li><li>Có thể uống nước lọc bình thường nhưng tránh cà phê, trà, nước ngọt hoặc rượu bia.</li><li>Thông báo cho bác sĩ các loại thuốc đang sử dụng hằng ngày.</li></ol>",
                        HinhAnh = "/images/banner/hero-slide-3-xet-nghiem.jpg",
                        DanhMuc = "Kiến thức sức khỏe",
                        NgayDang = DateTime.Now.AddDays(-3),
                        LuotXem = 76,
                        HienThi = true
                    },
                    new TinTuc
                    {
                        TieuDe = "Đội ngũ bác sĩ & dược sĩ tư vấn sử dụng thuốc an toàn đạt chuẩn GPP",
                        Slug = "tu-van-su-dung-thuoc-an-toan-chuan-gpp",
                        TomTat = "Nhà thuốc đạt chuẩn GPP tại MINDLAB Bến Tre cam kết cung ứng thuốc chính hãng, đúng phác đồ và tư vấn liều dùng rõ ràng.",
                        NoiDung = "<p>Sử dụng thuốc đúng cách, đúng liều lượng và đúng thời điểm đóng vai trò quyết định trong hiệu quả điều trị bệnh.</p><p>Tại Nhà thuốc đạt chuẩn GPP của Cơ Sở MINDLAB BẾN TRE, đội ngũ dược sĩ đại học và cao đẳng luôn đồng hành giải đáp mọi thắc mắc về tương tác thuốc và hướng dẫn bảo quản thuốc tại nhà an toàn.</p>",
                        HinhAnh = "/images/banner/hero-slide-2-kham-benh.jpg",
                        DanhMuc = "Đào tạo - tập huấn",
                        NgayDang = DateTime.Now.AddDays(-1),
                        LuotXem = 52,
                        HienThi = true
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
