CREATE DATABASE QuanLyPhongKhamRangHamMat;
GO

USE QuanLyPhongKhamRangHamMat;
GO

CREATE TABLE NguoiDung (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(100) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(200) NOT NULL,
    VaiTro NVARCHAR(50) NOT NULL CHECK (VaiTro IN ('Admin', 'NhanVien')),
    TrangThai BIT DEFAULT 1,
    NgayTao DATETIME2 DEFAULT SYSDATETIME()
);

CREATE TABLE BacSi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenBacSi NVARCHAR(200) NOT NULL,
    ChuyenKhoa NVARCHAR(200),
    SoDienThoai NVARCHAR(20),
    Email NVARCHAR(200),
    NgayTao DATETIME2 DEFAULT SYSDATETIME()
);

CREATE TABLE BenhNhan (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenBenhNhan NVARCHAR(200) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10) CHECK (GioiTinh IN ('Nam', 'Nu', 'Khac')),
    SoDienThoai NVARCHAR(20),
    DiaChi NVARCHAR(300),
    NgayTao DATETIME2 DEFAULT SYSDATETIME()
);

CREATE TABLE LichHen (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BenhNhanId INT NOT NULL,
    BacSiId INT NOT NULL,
    NgayHen DATE NOT NULL,
    GioHen TIME NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT 'ChoXacNhan'
        CHECK (TrangThai IN ('ChoXacNhan', 'DaXacNhan', 'DaKham', 'DaHuy')),
    GhiChu NVARCHAR(500),

    FOREIGN KEY (BenhNhanId) REFERENCES BenhNhan(Id),
    FOREIGN KEY (BacSiId) REFERENCES BacSi(Id)
);

CREATE TABLE HoSoKham (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BenhNhanId INT NOT NULL,
    BacSiId INT NOT NULL,
    ChanDoan NVARCHAR(500),
    PhuongPhapDieuTri NVARCHAR(500),
    GhiChu NVARCHAR(500),
    NgayKham DATETIME2 DEFAULT SYSDATETIME(),

    FOREIGN KEY (BenhNhanId) REFERENCES BenhNhan(Id),
    FOREIGN KEY (BacSiId) REFERENCES BacSi(Id)
);

CREATE TABLE DichVu (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TenDichVu NVARCHAR(200) NOT NULL,
    GiaTien DECIMAL(18,2) NOT NULL CHECK (GiaTien >= 0),
    MoTa NVARCHAR(500)
);

CREATE TABLE HoaDon (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BenhNhanId INT NOT NULL,
    NgayLap DATETIME2 DEFAULT SYSDATETIME(),
    TongTien DECIMAL(18,2) DEFAULT 0,

    FOREIGN KEY (BenhNhanId) REFERENCES BenhNhan(Id)
);

CREATE TABLE ChiTietHoaDon (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HoaDonId INT NOT NULL,
    DichVuId INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien AS (SoLuong * DonGia) PERSISTED,

    FOREIGN KEY (HoaDonId) REFERENCES HoaDon(Id),
    FOREIGN KEY (DichVuId) REFERENCES DichVu(Id)
);

CREATE TABLE ThanhToan (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HoaDonId INT NOT NULL,
    NgayThanhToan DATETIME2 DEFAULT SYSDATETIME(),
    SoTien DECIMAL(18,2) NOT NULL CHECK (SoTien >= 0),
    PhuongThuc NVARCHAR(50)
        CHECK (PhuongThuc IN ('TienMat', 'ChuyenKhoan', 'The')),

    FOREIGN KEY (HoaDonId) REFERENCES HoaDon(Id)
);

CREATE INDEX IX_BenhNhan_SDT ON BenhNhan(SoDienThoai);
CREATE INDEX IX_BacSi_SDT ON BacSi(SoDienThoai);
CREATE INDEX IX_LichHen_NgayHen ON LichHen(NgayHen);
CREATE INDEX IX_HoaDon_BenhNhanId ON HoaDon(BenhNhanId);

GO
CREATE TRIGGER trg_CapNhatTongTienHoaDon
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    UPDATE HoaDon
    SET TongTien = (
        SELECT ISNULL(SUM(ThanhTien), 0)
        FROM ChiTietHoaDon
        WHERE HoaDonId = HoaDon.Id
    );
END;
GO

CREATE VIEW vw_ChiTietHoaDon AS
SELECT 
    hd.Id AS HoaDonId,
    bn.TenBenhNhan,
    dv.TenDichVu,
    ct.SoLuong,
    ct.DonGia,
    ct.ThanhTien,
    hd.TongTien
FROM HoaDon hd
JOIN BenhNhan bn ON hd.BenhNhanId = bn.Id
JOIN ChiTietHoaDon ct ON hd.Id = ct.HoaDonId
JOIN DichVu dv ON ct.DichVuId = dv.Id;

INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, VaiTro, NgayTao)
VALUES ('admin', 'admin123', N'Quản Trị Viên', 'Admin', GETDATE())