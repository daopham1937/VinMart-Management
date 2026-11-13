IF DB_ID(N'QLBanHangVinMart') IS NULL
    CREATE DATABASE QLBanHangVinMart;
GO
USE QLBanHangVinMart;
GO
IF EXISTS (SELECT 1 FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo') AND name IN
('NhanVien','TaiKhoan','DanhMuc','SanPham','KhachHang','HoaDon','ChiTietHoaDon'))
    THROW 50001, 'Database already has VinMart tables. Script stopped to protect existing data.', 1;
GO

-- 1. BẢNG NHÂN VIÊN
CREATE TABLE dbo.NhanVien (
 MaNV INT IDENTITY(1,1) CONSTRAINT PK_NhanVien PRIMARY KEY,
 HoTen NVARCHAR(100) NOT NULL,
 GioiTinh NVARCHAR(10) NULL CONSTRAINT CK_NV_GioiTinh CHECK (GioiTinh IN (N'Nam',N'Nữ',N'Khác')),
 NgaySinh DATE NULL,
 SoDienThoai VARCHAR(15) NULL,
 DiaChi NVARCHAR(255) NULL,
 ChucVu NVARCHAR(50) NOT NULL,
 TrangThai BIT NOT NULL CONSTRAINT DF_NV_TrangThai DEFAULT 1,
 CONSTRAINT CK_NV_HoTen CHECK (LEN(LTRIM(RTRIM(HoTen))) > 0)
);
GO
-- 2. BẢNG TÀI KHOẢN: mật khẩu phải được băm an toàn bằng C# (PBKDF2), không lưu mật khẩu dạng văn bản
CREATE TABLE dbo.TaiKhoan (
 MaTK INT IDENTITY(1,1) CONSTRAINT PK_TaiKhoan PRIMARY KEY,
 MaNV INT NOT NULL CONSTRAINT UQ_TK_MaNV UNIQUE,
 TenDangNhap VARCHAR(50) NOT NULL CONSTRAINT UQ_TK_TenDangNhap UNIQUE,
 MatKhauHash VARCHAR(255) NOT NULL,
 VaiTro VARCHAR(20) NOT NULL CONSTRAINT CK_TK_VaiTro CHECK (VaiTro IN ('Admin','NhanVien')),
 TrangThai BIT NOT NULL CONSTRAINT DF_TK_TrangThai DEFAULT 1,
 CONSTRAINT FK_TK_NV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV)
);
GO
-- 3. BẢNG DANH MỤC
CREATE TABLE dbo.DanhMuc (
 MaDM INT IDENTITY(1,1) CONSTRAINT PK_DanhMuc PRIMARY KEY,
 TenDM NVARCHAR(100) NOT NULL CONSTRAINT UQ_DM_Ten UNIQUE,
 MoTa NVARCHAR(255) NULL,
 CONSTRAINT CK_DM_Ten CHECK (LEN(LTRIM(RTRIM(TenDM))) > 0)
);
GO
-- 4. BẢNG SẢN PHẨM
CREATE TABLE dbo.SanPham (
 MaSP INT IDENTITY(1,1) CONSTRAINT PK_SanPham PRIMARY KEY,
 MaDM INT NOT NULL,
 TenSP NVARCHAR(150) NOT NULL,
 DonViTinh NVARCHAR(30) NOT NULL,
 DonGia DECIMAL(18,2) NOT NULL CONSTRAINT CK_SP_Gia CHECK (DonGia >= 0),
 SoLuongTon INT NOT NULL CONSTRAINT DF_SP_Ton DEFAULT 0 CONSTRAINT CK_SP_Ton CHECK (SoLuongTon >= 0),
 TrangThai BIT NOT NULL CONSTRAINT DF_SP_TrangThai DEFAULT 1,
 CONSTRAINT FK_SP_DM FOREIGN KEY (MaDM) REFERENCES dbo.DanhMuc(MaDM),
 CONSTRAINT CK_SP_Ten CHECK (LEN(LTRIM(RTRIM(TenSP))) > 0)
);
GO
-- 5. BẢNG KHÁCH HÀNG: hóa đơn có thể không gắn với khách hàng cụ thể
CREATE TABLE dbo.KhachHang (
 MaKH INT IDENTITY(1,1) CONSTRAINT PK_KhachHang PRIMARY KEY,
 HoTen NVARCHAR(100) NOT NULL,
 SoDienThoai VARCHAR(15) NULL,
 DiaChi NVARCHAR(255) NULL
);
GO
CREATE UNIQUE INDEX UX_KH_SDT ON dbo.KhachHang(SoDienThoai) WHERE SoDienThoai IS NOT NULL;
GO
-- 6. BẢNG HÓA ĐƠN
CREATE TABLE dbo.HoaDon (
 MaHD INT IDENTITY(1,1) CONSTRAINT PK_HoaDon PRIMARY KEY,
 MaNV INT NOT NULL,
 MaKH INT NULL,
 NgayLap DATETIME2 NOT NULL CONSTRAINT DF_HD_Ngay DEFAULT SYSDATETIME(),
 TongTien DECIMAL(18,2) NOT NULL CONSTRAINT DF_HD_Tong DEFAULT 0 CONSTRAINT CK_HD_Tong CHECK (TongTien >= 0),
 PhuongThucTT NVARCHAR(30) NOT NULL CONSTRAINT CK_HD_PTTT CHECK (PhuongThucTT IN (N'Tiền mặt',N'Chuyển khoản')),
 CONSTRAINT FK_HD_NV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
 CONSTRAINT FK_HD_KH FOREIGN KEY (MaKH) REFERENCES dbo.KhachHang(MaKH)
);
GO
-- 7. BẢNG CHI TIẾT HÓA ĐƠN: lưu đơn giá tại thời điểm bán
CREATE TABLE dbo.ChiTietHoaDon (
 MaHD INT NOT NULL,
 MaSP INT NOT NULL,
 SoLuong INT NOT NULL CONSTRAINT CK_CT_SL CHECK (SoLuong > 0),
 DonGia DECIMAL(18,2) NOT NULL CONSTRAINT CK_CT_Gia CHECK (DonGia >= 0),
 ThanhTien AS CONVERT(DECIMAL(18,2), SoLuong * DonGia) PERSISTED,
 CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD,MaSP),
 CONSTRAINT FK_CT_HD FOREIGN KEY (MaHD) REFERENCES dbo.HoaDon(MaHD),
 CONSTRAINT FK_CT_SP FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP)
);
GO
CREATE INDEX IX_SP_MaDM ON dbo.SanPham(MaDM);
CREATE INDEX IX_HD_NgayLap ON dbo.HoaDon(NgayLap);
CREATE INDEX IX_HD_MaKH ON dbo.HoaDon(MaKH);
CREATE INDEX IX_CT_MaSP ON dbo.ChiTietHoaDon(MaSP);
GO

-- DỮ LIỆU MẪU NHÂN VIÊN (CHƯA TẠO MẬT KHẨU MẶC ĐỊNH)
INSERT dbo.NhanVien(HoTen,GioiTinh,NgaySinh,SoDienThoai,DiaChi,ChucVu) VALUES
(N'Nguyễn Văn Quản',N'Nam','1990-05-15','0901000001',N'Hà Nội',N'Quản lý'),
(N'Trần Thị Lan',N'Nữ','1998-09-20','0901000002',N'Hà Nội',N'Thu ngân'),
(N'Lê Minh Đức',N'Nam','1997-02-12','0901000003',N'Hà Nội',N'Thu ngân'),
(N'Phạm Thu Hà',N'Nữ','2000-06-08','0901000004',N'Hà Nội',N'Nhân viên'),
(N'Đỗ Quốc Huy',N'Nam','1999-12-03','0901000005',N'Hà Nội',N'Nhân viên');
GO
INSERT dbo.DanhMuc(TenDM,MoTa) VALUES
(N'Đồ uống',N'Nước uống đóng chai'),
(N'Bánh kẹo',N'Bánh, kẹo, đồ ăn vặt'),
(N'Thực phẩm khô',N'Mì, gạo và đồ khô'),
(N'Sữa và chế phẩm',N'Sữa, sữa chua'),
(N'Gia vị',N'Nước mắm, dầu ăn, muối'),
(N'Đồ gia dụng',N'Vật dụng trong gia đình');
GO
INSERT dbo.SanPham(MaDM,TenSP,DonViTinh,DonGia,SoLuongTon) VALUES
(1,N'Nước suối 500ml',N'Chai',6000,100),
(1,N'Nước cam 330ml',N'Lon',12000,80),
(1,N'Trà xanh 455ml',N'Chai',10000,70),
(1,N'Cà phê lon',N'Lon',15000,60),
(2,N'Bánh quy bơ',N'Hộp',35000,50),
(2,N'Bánh gạo',N'Gói',18000,90),
(2,N'Kẹo trái cây',N'Gói',22000,65),
(2,N'Sô cô la thanh',N'Thanh',25000,40),
(3,N'Mì ăn liền',N'Gói',5000,200),
(3,N'Gạo thơm 5kg',N'Túi',125000,35),
(3,N'Bún khô 500g',N'Gói',23000,55),
(3,N'Cháo ăn liền',N'Gói',8000,95),
(4,N'Sữa tươi 1L',N'Hộp',34000,75),
(4,N'Sữa chua 4 hộp',N'Lốc',28000,70),
(4,N'Sữa đặc',N'Lon',26000,50),
(5,N'Nước mắm 500ml',N'Chai',42000,45),
(5,N'Dầu ăn 1L',N'Chai',49000,50),
(5,N'Muối i-ốt 500g',N'Gói',7000,120),
(6,N'Khăn giấy',N'Gói',18000,85),
(6,N'Nước rửa chén',N'Chai',32000,60);
GO
INSERT dbo.KhachHang(HoTen,SoDienThoai,DiaChi) VALUES
(N'Nguyễn Thị Mai','0912000001',N'Hà Nội'),
(N'Phạm Văn Nam','0912000002',N'Hà Nội'),
(N'Trần Minh Anh','0912000003',N'Hà Nội'),
(N'Lê Thu Hương','0912000004',N'Hà Nội'),
(N'Hoàng Văn Bình','0912000005',N'Hà Nội'),
(N'Đỗ Thị Linh','0912000006',N'Hà Nội'),
(N'Vũ Quốc Tuấn','0912000007',N'Hà Nội'),
(N'Bùi Ngọc Hà','0912000008',N'Hà Nội'),
(N'Nguyễn Đức Long','0912000009',N'Hà Nội'),
(N'Phan Thị Hoa','0912000010',N'Hà Nội');
GO

-- DỮ LIỆU MẪU BÁN HÀNG: thêm chi tiết, tính tổng tiền và trừ tồn kho trong cùng một giao dịch
SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRANSACTION;
 INSERT dbo.HoaDon(MaNV,MaKH,NgayLap,PhuongThucTT) VALUES
 (2,1,DATEADD(DAY,-3,SYSDATETIME()),N'Tiền mặt'),
 (3,2,DATEADD(DAY,-2,SYSDATETIME()),N'Chuyển khoản'),
 (2,NULL,DATEADD(DAY,-1,SYSDATETIME()),N'Tiền mặt'),
 (3,3,SYSDATETIME(),N'Chuyển khoản'),
 (2,4,SYSDATETIME(),N'Tiền mặt');
 INSERT dbo.ChiTietHoaDon(MaHD,MaSP,SoLuong,DonGia) VALUES
 (1,1,2,6000),(1,5,1,35000),(1,9,3,5000),
 (2,10,1,125000),(2,13,2,34000),
 (3,2,2,12000),(3,6,1,18000),
 (4,17,1,49000),(4,18,2,7000),(4,19,1,18000),
 (5,3,2,10000),(5,14,1,28000);
 UPDATE sp SET SoLuongTon = sp.SoLuongTon - s.SL
 FROM dbo.SanPham sp
 JOIN (SELECT MaSP,SUM(SoLuong) SL FROM dbo.ChiTietHoaDon GROUP BY MaSP) s ON s.MaSP=sp.MaSP;
 UPDATE hd SET TongTien = s.Tong
 FROM dbo.HoaDon hd
 JOIN (SELECT MaHD,SUM(ThanhTien) Tong FROM dbo.ChiTietHoaDon GROUP BY MaHD) s ON s.MaHD=hd.MaHD;
 COMMIT TRANSACTION;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
GO

-- CÁC TRUY VẤN THỐNG KÊ MẪU (chạy riêng trong SSMS hoặc dùng cho ThongKeDAL)
-- Thống kê doanh thu theo ngày
SELECT CAST(NgayLap AS DATE) AS Ngay, COUNT(*) AS SoHoaDon, SUM(TongTien) AS DoanhThu
FROM dbo.HoaDon GROUP BY CAST(NgayLap AS DATE) ORDER BY Ngay DESC;
-- Thống kê sản phẩm bán chạy nhất
SELECT TOP (10) sp.MaSP, sp.TenSP, SUM(ct.SoLuong) AS SoLuongDaBan,
       SUM(ct.ThanhTien) AS DoanhThu
FROM dbo.ChiTietHoaDon ct JOIN dbo.SanPham sp ON sp.MaSP=ct.MaSP
GROUP BY sp.MaSP,sp.TenSP ORDER BY SoLuongDaBan DESC;
-- Danh sách sản phẩm sắp hết hàng
SELECT MaSP,TenSP,SoLuongTon FROM dbo.SanPham WHERE SoLuongTon <= 10 ORDER BY SoLuongTon;
-- Đếm số bản ghi của từng bảng
SELECT 'NhanVien' Bang, COUNT(*) SoDong FROM dbo.NhanVien
UNION ALL SELECT 'TaiKhoan',COUNT(*) FROM dbo.TaiKhoan
UNION ALL SELECT 'DanhMuc',COUNT(*) FROM dbo.DanhMuc
UNION ALL SELECT 'SanPham',COUNT(*) FROM dbo.SanPham
UNION ALL SELECT 'KhachHang',COUNT(*) FROM dbo.KhachHang
UNION ALL SELECT 'HoaDon',COUNT(*) FROM dbo.HoaDon
UNION ALL SELECT 'ChiTietHoaDon',COUNT(*) FROM dbo.ChiTietHoaDon;
GO
-- BƯỚC TIẾP THEO: tạo tài khoản Admin ban đầu bằng C#, sử dụng PBKDF2 với muối ngẫu nhiên để băm mật khẩu.
-- Khi bán hàng thực tế, cần tạo hóa đơn, thêm chi tiết, trừ tồn kho và cập nhật tổng tiền
-- trong một giao dịch SQL; chỉ cho phép trừ kho khi số lượng tồn đủ đáp ứng số lượng mua.




USE QLBanHangVinMart;
GO

-- Kiểm tra dữ liệu nhân viên
SELECT MaNV, HoTen, ChucVu, TrangThai
FROM dbo.NhanVien;

-- Kiểm tra tài khoản hiện có
SELECT MaTK, MaNV, TenDangNhap, VaiTro, TrangThai
FROM dbo.TaiKhoan;
