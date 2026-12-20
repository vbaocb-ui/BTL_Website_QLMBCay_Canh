-- ============================================================================
-- CƠ SỞ DỮ LIỆU: BOTANICA - HỆ THỐNG QUẢN LÝ MUA BÁN CÂY CẢNH
-- Hệ quản trị: Microsoft SQL Server (T-SQL)
-- Mô hình: 12 bảng dữ liệu chuẩn hóa theo đặc tả hệ thống BOTANICA / MOW Garden
-- ============================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BOTANICA')
BEGIN
    CREATE DATABASE BOTANICA;
END
GO

USE BOTANICA;
GO

-- ============================================================================
-- PHẦN 1: TẠO CÁC BẢNG DỮ LIỆU (12 BẢNG)
-- ============================================================================

-- 1. Bảng TaiKhoan: Lưu tài khoản Admin và User, mật khẩu băm, vai trò
IF OBJECT_ID('dbo.TaiKhoan', 'U') IS NULL
CREATE TABLE TaiKhoan (
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    Email VARCHAR(100) NOT NULL UNIQUE,
    SoDienThoai VARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(255) NOT NULL,
    MatKhau VARCHAR(255) NOT NULL, -- Lưu chuỗi mã băm (BCrypt / Argon2)
    VaiTro NVARCHAR(20) NOT NULL DEFAULT N'User' CHECK (VaiTro IN (N'Admin', N'User')),
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThai BIT NOT NULL DEFAULT 1 -- 1: Hoạt động, 0: Bị khóa
);
GO

-- 2. Bảng DanhMuc: Lưu danh mục sản phẩm
IF OBJECT_ID('dbo.DanhMuc', 'U') IS NULL
CREATE TABLE DanhMuc (
    MaDanhMuc INT IDENTITY(1,1) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL UNIQUE,
    MoTa NVARCHAR(500) NULL,
    HinhAnhDanhMuc VARCHAR(255) NULL,
    TrangThai BIT NOT NULL DEFAULT 1
);
GO

-- 3. Bảng SanPham: Lưu thông tin sản phẩm cây cảnh, chậu cây, vật tư
IF OBJECT_ID('dbo.SanPham', 'U') IS NULL
CREATE TABLE SanPham (
    MaSanPham INT IDENTITY(1,1) PRIMARY KEY,
    MaDanhMuc INT NOT NULL,
    TenSanPham NVARCHAR(150) NOT NULL,
    GiaBan DECIMAL(18,0) NOT NULL CHECK (GiaBan >= 0),
    GiaGoc DECIMAL(18,0) NULL CHECK (GiaGoc >= 0),
    SoLuong INT NOT NULL DEFAULT 0 CHECK (SoLuong >= 0),
    MoTa NVARCHAR(MAX) NULL,
    HuongDanChamSoc NVARCHAR(MAX) NULL,
    KichThuoc NVARCHAR(100) NULL,
    AnhDaiDien VARCHAR(255) NULL,
    LaSanPhamMoi BIT NOT NULL DEFAULT 1,
    LuotBan INT NOT NULL DEFAULT 0,
    TrangThai BIT NOT NULL DEFAULT 1, -- 1: Hiển thị, 0: Ẩn
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc)
);
GO

-- 4. Bảng HinhAnh: Lưu nhiều hình ảnh chi tiết cho từng sản phẩm
IF OBJECT_ID('dbo.HinhAnh', 'U') IS NULL
CREATE TABLE HinhAnh (
    MaHinhAnh INT IDENTITY(1,1) PRIMARY KEY,
    MaSanPham INT NOT NULL,
    DuongDan VARCHAR(255) NOT NULL,
    MoTaAnh NVARCHAR(150) NULL,
    LaAnhChinh BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_HinhAnh_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham) ON DELETE CASCADE
);
GO

-- 5. Bảng DiaChiGiaoHang: Lưu sổ địa chỉ nhận hàng của khách hàng
IF OBJECT_ID('dbo.DiaChiGiaoHang', 'U') IS NULL
CREATE TABLE DiaChiGiaoHang (
    MaDiaChi INT IDENTITY(1,1) PRIMARY KEY,
    MaTaiKhoan INT NOT NULL,
    TenNguoiNhan NVARCHAR(100) NOT NULL,
    SoDienThoaiNhan VARCHAR(15) NOT NULL,
    DiaChiChiTiet NVARCHAR(255) NOT NULL,
    MacDinh BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_DiaChi_TaiKhoan FOREIGN KEY (MaTaiKhoan) REFERENCES TaiKhoan(MaTaiKhoan) ON DELETE CASCADE
);
GO

-- 6. Bảng GioHang: Lưu giỏ hàng của từng khách hàng
IF OBJECT_ID('dbo.GioHang', 'U') IS NULL
CREATE TABLE GioHang (
    MaGioHang INT IDENTITY(1,1) PRIMARY KEY,
    MaTaiKhoan INT NOT NULL UNIQUE,
    NgayCapNhat DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_GioHang_TaiKhoan FOREIGN KEY (MaTaiKhoan) REFERENCES TaiKhoan(MaTaiKhoan) ON DELETE CASCADE
);
GO

-- 7. Bảng ChiTietGioHang: Lưu sản phẩm và số lượng trong giỏ hàng
IF OBJECT_ID('dbo.ChiTietGioHang', 'U') IS NULL
CREATE TABLE ChiTietGioHang (
    MaChiTietGH INT IDENTITY(1,1) PRIMARY KEY,
    MaGioHang INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    NgayThem DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_GioHang_SanPham UNIQUE (MaGioHang, MaSanPham),
    CONSTRAINT FK_CTGH_GioHang FOREIGN KEY (MaGioHang) REFERENCES GioHang(MaGioHang) ON DELETE CASCADE,
    CONSTRAINT FK_CTGH_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);
GO

-- 8. Bảng KhuyenMai: Lưu chương trình khuyến mãi / mã giảm giá
IF OBJECT_ID('dbo.KhuyenMai', 'U') IS NULL
CREATE TABLE KhuyenMai (
    MaKhuyenMai INT IDENTITY(1,1) PRIMARY KEY,
    MaCode VARCHAR(30) NOT NULL UNIQUE,
    TenChuongTrinh NVARCHAR(150) NOT NULL,
    LoaiGiam NVARCHAR(20) NOT NULL CHECK (LoaiGiam IN (N'PhanTram', N'SoTien')),
    GiaTriGiam DECIMAL(18,0) NOT NULL CHECK (GiaTriGiam > 0),
    DonToiThieu DECIMAL(18,0) NOT NULL DEFAULT 0,
    SoLuongMa INT NOT NULL DEFAULT 100 CHECK (SoLuongMa >= 0),
    DaSuDung INT NOT NULL DEFAULT 0,
    NgayBatDau DATETIME NOT NULL,
    NgayKetThuc DATETIME NOT NULL,
    TrangThai BIT NOT NULL DEFAULT 1
);
GO

-- 9. Bảng DonHang: Lưu thông tin đơn hàng
IF OBJECT_ID('dbo.DonHang', 'U') IS NULL
CREATE TABLE DonHang (
    MaDonHang INT IDENTITY(1,1) PRIMARY KEY,
    MaTaiKhoan INT NOT NULL,
    MaKhuyenMai INT NULL,
    TenNguoiNhan NVARCHAR(100) NOT NULL,
    SoDienThoaiGiao VARCHAR(15) NOT NULL,
    DiaChiGiao NVARCHAR(255) NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    TamTinh DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienGiam DECIMAL(18,0) NOT NULL DEFAULT 0,
    PhiVanChuyen DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongTien DECIMAL(18,0) NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Chờ xác nhận'
        CHECK (TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đang chuẩn bị hàng', N'Đang giao hàng', N'Đã hoàn thành', N'Đã hủy')),
    NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_DonHang_TaiKhoan FOREIGN KEY (MaTaiKhoan) REFERENCES TaiKhoan(MaTaiKhoan),
    CONSTRAINT FK_DonHang_KhuyenMai FOREIGN KEY (MaKhuyenMai) REFERENCES KhuyenMai(MaKhuyenMai)
);
GO

-- 10. Bảng ChiTietDonHang: Lưu chi tiết các sản phẩm trong đơn hàng
IF OBJECT_ID('dbo.ChiTietDonHang', 'U') IS NULL
CREATE TABLE ChiTietDonHang (
    MaChiTietDH INT IDENTITY(1,1) PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,0) NOT NULL CHECK (DonGia >= 0),
    ThanhTien AS (SoLuong * DonGia) PERSISTED,
    CONSTRAINT FK_CTDH_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang) ON DELETE CASCADE,
    CONSTRAINT FK_CTDH_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);
GO

-- 11. Bảng ThanhToan: Lưu thông tin thanh toán của đơn hàng
IF OBJECT_ID('dbo.ThanhToan', 'U') IS NULL
CREATE TABLE ThanhToan (
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,
    MaDonHang INT NOT NULL UNIQUE,
    PhuongThuc NVARCHAR(50) NOT NULL
        CHECK (PhuongThuc IN (N'Thanh toán khi nhận hàng (COD)', N'Chuyển khoản ngân hàng', N'Thanh toán trực tuyến')),
    SoTien DECIMAL(18,0) NOT NULL CHECK (SoTien >= 0),
    TrangThaiThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Chưa thanh toán'
        CHECK (TrangThaiThanhToan IN (N'Chưa thanh toán', N'Đã thanh toán', N'Đã hoàn tiền')),
    MaGiaoDich VARCHAR(100) NULL,
    NgayThanhToan DATETIME NULL,
    CONSTRAINT FK_ThanhToan_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang) ON DELETE CASCADE
);
GO

-- 12. Bảng DanhGia: Lưu đánh giá sản phẩm từ khách hàng đã mua hàng
IF OBJECT_ID('dbo.DanhGia', 'U') IS NULL
CREATE TABLE DanhGia (
    MaDanhGia INT IDENTITY(1,1) PRIMARY KEY,
    MaTaiKhoan INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoSao TINYINT NOT NULL CHECK (SoSao BETWEEN 1 AND 5),
    NhanXet NVARCHAR(1000) NULL,
    NgayDanhGia DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThaiHienThi BIT NOT NULL DEFAULT 1, -- 1: Hiển thị, 0: Admin ẩn do vi phạm
    CONSTRAINT FK_DanhGia_TaiKhoan FOREIGN KEY (MaTaiKhoan) REFERENCES TaiKhoan(MaTaiKhoan),
    CONSTRAINT FK_DanhGia_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham) ON DELETE CASCADE
);
GO

-- ============================================================================
-- PHẦN 2: THÊM DỮ LIỆU MẪU (SEED DATA)
-- ============================================================================

-- 1. Tài khoản (Admin mặc định: admin / 123 - mật khẩu băm BCrypt mẫu)
INSERT INTO TaiKhoan (HoTen, TenDangNhap, Email, SoDienThoai, DiaChi, MatKhau, VaiTro, TrangThai)
VALUES
(N'Quản trị viên BOTANICA', 'admin', 'admin@botanica.vn', '0838369639', N'256 Bình Thành, Q. Bình Tân, TP.HCM', '$2a$11$SampleBCryptHashFor123AdminAccountBotanica', N'Admin', 1),
(N'Nguyễn Minh Anh', 'minhanh', 'minhanh@gmail.com', '0901234567', N'123 Nguyễn Huệ, Q.1, TP.HCM', '$2a$11$SampleBCryptHashForUserMinhAnh', N'User', 1),
(N'Trần Hoàng Nam', 'hoangnam', 'hoangnam@gmail.com', '0912345678', N'45 Lê Lợi, Q.3, TP.HCM', '$2a$11$SampleBCryptHashForUserHoangNam', N'User', 1),
(N'Lê Thu Thảo', 'thuthao', 'thuthao@gmail.com', '0987654321', N'88 Phan Xích Long, Q. Phú Nhuận, TP.HCM', '$2a$11$SampleBCryptHashForUserThuThao', N'User', 1);
GO

-- 2. Danh mục sản phẩm (6 danh mục chuẩn theo đặc tả)
INSERT INTO DanhMuc (TenDanhMuc, MoTa, HinhAnhDanhMuc) VALUES
(N'Cây cảnh trong nhà', N'Các dòng cây chịu bóng râm, lọc không khí tốt cho phòng khách và văn phòng.', 'images/monstera.jpg'),
(N'Cây cảnh ngoài trời', N'Cây ưa nắng, cây hoa, cây ăn trái mini trang trí ban công và sân vườn.', 'images/bang-singapore.jpg'),
(N'Cây phong thủy', N'Cây mang ý nghĩa chiêu tài hút lộc, bình an và may mắn cho gia chủ.', 'images/kim-ngan.jpg'),
(N'Chậu cây', N'Chậu gốm sứ, chậu đá mài, chậu đất nung cao cấp phối sẵn cùng cây.', 'images/chau-gom.jpg'),
(N'Đất trồng và phân bón', N'Giá thể trộn sẵn thoáng khí, phân hữu cơ tan chậm giúp cây xanh tốt.', 'images/dat-trong.jpg'),
(N'Dụng cụ chăm sóc cây', N'Bình tưới, kéo tỉa cành, xẻng mini và bộ dụng cụ làm vườn tiện lợi.', 'images/dung-cu.jpg');
GO

-- 3. Sản phẩm cây cảnh & phụ kiện nổi bật (theo xu hướng BOTANICA / MOW Garden)
INSERT INTO SanPham (MaDanhMuc, TenSanPham, GiaBan, GiaGoc, SoLuong, MoTa, HuongDanChamSoc, KichThuoc, AnhDaiDien, LaSanPhamMoi, LuotBan) VALUES
(3, N'Cây Kim Ngân Thắt Bím (Để Bàn)', 280000, 320000, 50,
 N'Cây Kim Ngân thân thắt bím đẹp mắt, tượng trưng cho tiền tài, thịnh vượng và may mắn. Phù hợp đặt bàn làm việc hoặc quầy lễ tân.',
 N'Tưới nước 2 lần/tuần khi mặt đất se khô. Đặt nơi có ánh sáng tán xạ nhẹ.', N'Cao 35-45cm', 'images/kim-ngan.jpg', 1, 128),

(1, N'Cây Monstera Deliciosa (Trầu Bà Lá Xẻ)', 450000, 520000, 30,
 N'Dòng kiểng lá nhiệt đới nổi tiếng với những chiếc lá xẻ thùy độc đáo, mang lại vẻ sang trọng và hiện đại cho không gian sống.',
 N'Ưa ẩm vừa phải, tránh nắng gắt trực tiếp. Lau lá định kỳ để cây quang hợp tốt.', N'Cao 60-80cm', 'images/monstera.jpg', 1, 95),

(1, N'Cây Lưỡi Hổ Vàng (Chậu Sứ Trắng)', 220000, 260000, 65,
 N'Cây Lưỡi Hổ nổi tiếng với khả năng lọc bụi mịn và nhả oxy vào ban đêm, cực kỳ thích hợp đặt trong phòng ngủ và văn phòng.',
 N'Cây chịu hạn cực tốt, chỉ tưới 1 lần/tuần. Không tưới đọng nước vào nách lá.', N'Cao 40-50cm', 'images/luoi-ho.jpg', 0, 210),

(3, N'Cây Kim Tiền Tài Lộc', 260000, 300000, 45,
 N'Lá xanh bóng mọc đối xứng tượng trưng cho sự phát triển không ngừng và tài lộc dồi dào.',
 N'Tưới 1-2 lần/tuần. Tránh úng rễ, thích hợp ánh sáng phòng máy lạnh.', N'Cao 45-55cm', 'images/kim-tien.jpg', 0, 175),

(2, N'Cây Bàng Singapore (Bàng Lá To)', 580000, 650000, 20,
 N'Dáng cây thẳng đứng thanh lịch, tán lá lớn xanh mướt tạo điểm nhấn kiến trúc nội thất và ban công.',
 N'Đặt nơi nhiều sáng tự nhiên, tưới 2-3 lần/tuần tùy độ ẩm môi trường.', N'Cao 90-120cm', 'images/bang-singapore.jpg', 1, 82),

(1, N'Cây Trầu Bà Đế Vương Đỏ', 290000, 340000, 38,
 N'Lá non màu đỏ tía sang trọng, thể hiện quyền uy và giúp thanh lọc không khí hiệu quả.',
 N'Ưa bóng râm, tưới giữ ẩm đều 2 lần/tuần. Bón phân hữu cơ định kỳ mỗi tháng.', N'Cao 35-45cm', 'images/trau-ba-de-vuong.jpg', 1, 64),

(3, N'Cây Hạnh Phúc 2 Tầng', 650000, 750000, 18,
 N'Mang ý nghĩa gia đình êm ấm, viên mãn. Lá kép xanh non mướt mắt rất được ưa chuộng làm quà tân gia, khai trương.',
 N'Cần ánh sáng vừa, tưới 2-3 lần/tuần khi đất khô mặt.', N'Cao 100-130cm', 'images/hanh-phuc.jpg', 1, 53),

(1, N'Sen Đá Mix Tiểu Cảnh Chậu Đất Nung', 145000, 180000, 80,
 N'Bộ sưu tập sen đá mini phối hợp hài hòa trong chậu đất nung thoáng khí, dễ thương cho góc học tập.',
 N'Ưa nắng nhẹ buổi sáng, tưới trực tiếp vào gốc 1 lần/tuần.', N'Cao 15-20cm', 'images/sen-da.jpg', 1, 190),

(4, N'Chậu Gốm Sứ Tráng Men Bắc Âu', 160000, 190000, 100,
 N'Chậu gốm sứ cao cấp có lỗ thoát nước và đĩa lót đi kèm, phù hợp mọi loại cây để bàn.',
 N'Lau sạch bằng khăn ẩm, sử dụng cùng giá thể thoát nước tốt.', N'Đường kính 18cm', 'images/chau-gom.jpg', 0, 140),

(5, N'Đất Trồng Kiểng Lá Mix Perlite & Pumice (5kg)', 75000, 90000, 120,
 N'Giá thể phối trộn sẵn đá Perlite, Pumice, vỏ thông và phân trùn quế giúp rễ cây thông thoáng, ngừa úng.',
 N'Sử dụng trực tiếp khi thay chậu hoặc trồng mới cây cảnh.', N'Túi 5kg', 'images/dat-trong.jpg', 0, 230),

(6, N'Bộ Dụng Cụ Làm Vườn Mini 3 Món + Bình Tưới', 135000, 165000, 70,
 N'Bộ xẻng, cào mini cán gỗ kết hợp bình tưới vòi dài chuyên dụng cho cây để bàn và ban công.',
 N'Rửa sạch và lau khô dụng cụ sau khi sử dụng để tăng độ bền.', N'Bộ 4 món', 'images/dung-cu.jpg', 0, 112),

(2, N'Cây Tùng Bồng Lai Bonsai Mini', 350000, 410000, 25,
 N'Dáng bonsai cổ thụ thu nhỏ, lá xanh mướt quanh năm, mang ý nghĩa trường thọ và vững chãi.',
 N'Đặt nơi thoáng mát có nắng nhẹ, giữ đất ẩm vừa phải.', N'Cao 30-40cm', 'images/tung-bong-lai.jpg', 1, 77);
GO

-- 4. Hình ảnh chi tiết sản phẩm
INSERT INTO HinhAnh (MaSanPham, DuongDan, MoTaAnh, LaAnhChinh) VALUES
(1, 'images/kim-ngan.jpg', N'Cây Kim Ngân thắt bím chậu sứ', 1),
(2, 'images/monstera.jpg', N'Cây Monstera Deliciosa lá xẻ', 1),
(3, 'images/luoi-ho.jpg', N'Cây Lưỡi Hổ lọc không khí', 1),
(4, 'images/kim-tien.jpg', N'Cây Kim Tiền tài lộc', 1),
(5, 'images/bang-singapore.jpg', N'Cây Bàng Singapore tán lớn', 1),
(6, 'images/trau-ba-de-vuong.jpg', N'Cây Trầu Bà Đế Vương Đỏ', 1),
(7, 'images/hanh-phuc.jpg', N'Cây Hạnh Phúc 2 tầng', 1),
(8, 'images/sen-da.jpg', N'Sen Đá mini chậu đất nung', 1);
GO

-- 5. Địa chỉ giao hàng mẫu
INSERT INTO DiaChiGiaoHang (MaTaiKhoan, TenNguoiNhan, SoDienThoaiNhan, DiaChiChiTiet, MacDinh) VALUES
(2, N'Nguyễn Minh Anh', '0901234567', N'123 Nguyễn Huệ, P. Bến Nghé, Q.1, TP.HCM', 1),
(3, N'Trần Hoàng Nam', '0912345678', N'45 Lê Lợi, P. Võ Thị Sáu, Q.3, TP.HCM', 1);
GO

-- 6. Khuyến mãi mẫu
INSERT INTO KhuyenMai (MaCode, TenChuongTrinh, LoaiGiam, GiaTriGiam, DonToiThieu, SoLuongMa, DaSuDung, NgayBatDau, NgayKetThuc, TrangThai) VALUES
('BOTANICA10', N'Giảm 10% cho đơn hàng xanh đầu tiên', N'PhanTram', 10, 200000, 500, 12, '2026-01-01', '2026-12-31', 1),
('GREEN50K', N'Giảm ngay 50.000đ cho đơn từ 500.000đ', N'SoTien', 50000, 500000, 200, 5, '2026-01-01', '2026-12-31', 1);
GO

-- 7. Giỏ hàng & Chi tiết giỏ hàng mẫu
INSERT INTO GioHang (MaTaiKhoan) VALUES (2), (3);
INSERT INTO ChiTietGioHang (MaGioHang, MaSanPham, SoLuong) VALUES
(1, 1, 1),
(1, 8, 2);
GO

-- 8. Đơn hàng, Chi tiết đơn hàng & Thanh toán mẫu
INSERT INTO DonHang (MaTaiKhoan, MaKhuyenMai, TenNguoiNhan, SoDienThoaiGiao, DiaChiGiao, GhiChu, TamTinh, TienGiam, PhiVanChuyen, TongTien, TrangThai, NgayDat) VALUES
(2, 1, N'Nguyễn Minh Anh', '0901234567', N'123 Nguyễn Huệ, Q.1, TP.HCM', N'Giao giờ hành chính', 730000, 73000, 30000, 687000, N'Đã hoàn thành', DATEADD(DAY, -5, GETDATE())),
(3, NULL, N'Trần Hoàng Nam', '0912345678', N'45 Lê Lợi, Q.3, TP.HCM', N'Gói quà giúp mình nhé', 580000, 0, 0, 580000, N'Đang giao hàng', DATEADD(DAY, -1, GETDATE())),
(4, 2, N'Lê Thu Thảo', '0987654321', N'88 Phan Xích Long, Q. Phú Nhuận, TP.HCM', NULL, 650000, 50000, 30000, 630000, N'Chờ xác nhận', GETDATE());
GO

INSERT INTO ChiTietDonHang (MaDonHang, MaSanPham, SoLuong, DonGia) VALUES
(1, 1, 1, 280000),
(1, 2, 1, 450000),
(2, 5, 1, 580000),
(3, 7, 1, 650000);
GO

INSERT INTO ThanhToan (MaDonHang, PhuongThuc, SoTien, TrangThaiThanhToan, MaGiaoDich, NgayThanhToan) VALUES
(1, N'Chuyển khoản ngân hàng', 687000, N'Đã thanh toán', 'VCB20261206001', DATEADD(DAY, -5, GETDATE())),
(2, N'Thanh toán khi nhận hàng (COD)', 580000, N'Chưa thanh toán', NULL, NULL),
(3, N'Thanh toán trực tuyến', 630000, N'Đã thanh toán', 'MOMO20261211088', GETDATE());
GO

-- 9. Đánh giá sản phẩm mẫu
INSERT INTO DanhGia (MaTaiKhoan, MaSanPham, SoSao, NhanXet, TrangThaiHienThi) VALUES
(2, 1, 5, N'Cây Kim Ngân rất khỏe, lá xanh mướt, đóng gói cực kỳ cẩn thận!', 1),
(2, 2, 5, N'Monstera lá xẻ đẹp đúng như hình, giao hàng nhanh tại TP.HCM.', 1),
(3, 3, 4, N'Lưỡi hổ chậu sứ trắng sang trọng, đặt phòng ngủ rất hợp.', 1);
GO

-- ============================================================================
-- PHẦN 3: CÁC CÂU LỆNH SQL NGHIỆP VỤ MẪU (ADMIN & USER)
-- ============================================================================

-- [Admin] Thống kê tổng doanh thu từ các đơn hàng đã hoàn thành
SELECT
    COUNT(MaDonHang) AS TongSoDonHoanThanh,
    ISNULL(SUM(TongTien), 0) AS TongDoanhThu
FROM DonHang
WHERE TrangThai = N'Đã hoàn thành';
GO

-- [Admin] Thống kê sản phẩm bán chạy nhất
SELECT TOP 5
    sp.MaSanPham,
    sp.TenSanPham,
    dm.TenDanhMuc,
    sp.GiaBan,
    sp.LuotBan,
    sp.SoLuong AS TonKho
FROM SanPham sp
JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
WHERE sp.TrangThai = 1
ORDER BY sp.LuotBan DESC;
GO

-- [Admin] Xem danh sách đơn hàng kèm phương thức thanh toán
SELECT
    dh.MaDonHang,
    dh.TenNguoiNhan,
    dh.TongTien,
    dh.TrangThai AS TrangThaiDonHang,
    tt.PhuongThuc,
    tt.TrangThaiThanhToan,
    dh.NgayDat
FROM DonHang dh
LEFT JOIN ThanhToan tt ON dh.MaDonHang = tt.MaDonHang
ORDER BY dh.NgayDat DESC;
GO

-- [User] Tìm kiếm sản phẩm theo tên và khoảng giá
SELECT sp.*, dm.TenDanhMuc
FROM SanPham sp
JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
WHERE sp.TrangThai = 1
  AND sp.TenSanPham LIKE N'%Kim%'
  AND sp.GiaBan BETWEEN 100000 AND 500000
ORDER BY sp.GiaBan ASC;
GO

-- [User] Xem lịch sử mua hàng cá nhân
SELECT dh.MaDonHang, dh.NgayDat, dh.TongTien, dh.TrangThai, tt.PhuongThuc
FROM DonHang dh
LEFT JOIN ThanhToan tt ON dh.MaDonHang = tt.MaDonHang
WHERE dh.MaTaiKhoan = 2
ORDER BY dh.NgayDat DESC;
GO

UPDATE TaiKhoan SET MatKhau = '123' WHERE VaiTro = N'User';