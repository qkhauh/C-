IF DB_ID('QLTNV') IS NOT NULL
BEGIN
    ALTER DATABASE QLTNV SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLTNV;
END
GO
CREATE DATABASE QLTNV;
GO
USE QLTNV;
GO


CREATE TABLE TinhNguyenVien(
    MaTNV NVARCHAR(6) NOT NULL,
    HoTen NVARCHAR(50) NOT NULL,
    GioiTinh TINYINT NOT NULL,
    NgaySinh DATE NOT NULL,
    SDT NVARCHAR(15) NOT NULL,
    Lop NVARCHAR(10) NOT NULL,
    MSSV NVARCHAR(20) NOT NULL,
    DiaChi NVARCHAR(MAX) NOT NULL,
    GMAIL NVARCHAR(100) NOT NULL,

    MaTo NVARCHAR(2) NOT NULL,
    MaBan NVARCHAR(2) NOT NULL,
    CONSTRAINT PK_TinhNguyenVien PRIMARY KEY (MaTNV)
);
GO

CREATE TABLE QLTo(
    MaTo NVARCHAR(2) NOT NULL,
    TenTo NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_QLTo PRIMARY KEY (MaTo)
);
GO

CREATE TABLE QLBan(
    MaBan NVARCHAR(2) NOT NULL,
    TenBan NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_QLBan PRIMARY KEY (MaBan)
);
GO

CREATE TABLE SuKien (
	MaSK NVARCHAR(3) NOT NULL,
	TenSK NVARCHAR(50) NOT NULL,
	NgayBatDau DATE NOT NULL,
	NgayKetThuc DATE NOT NULL,
	DiaDiem NVARCHAR(50) NOT NULL,
	SoLuong INT NOT NULL, 
	CONSTRAINT PK_SuKien PRIMARY KEY (MaSK)
);
GO

CREATE TABLE ChiTietSK (
	MaTNV NVARCHAR(6) NOT NULL,
	MaSK NVARCHAR(3) NOT NULL,
	CONSTRAINT PK_ChiTietSK PRIMARY KEY(MaTNV, MaSK)
);
GO

CREATE TABLE TaiKhoan(
    MaTaiKhoan NVARCHAR(4) NOT NULL,
    HoVaTen NVARCHAR(50) NOT NULL,
    TenDangNhap NVARCHAR(20) NOT NULL,
    MatKhau NVARCHAR(100) NOT NULL,
    QuyenHan NVARCHAR(10) NOT NULL,
    GhiChu NVARCHAR(MAX),
    CONSTRAINT PK_TaiKhoan PRIMARY KEY (MaTaiKhoan)
);
GO

INSERT INTO QLTo (MaTo, TenTo) VALUES ('01', N'Tổ 1');
INSERT INTO QLTo (MaTo, TenTo) VALUES ('02', N'Tổ 2');
INSERT INTO QLTo (MaTo, TenTo) VALUES ('03', N'Tổ 3');
INSERT INTO QLTo (MaTo, TenTo) VALUES ('04', N'Tổ 4');
INSERT INTO QLTo (MaTo, TenTo) VALUES ('05', N'Tổ 5');
GO

INSERT INTO QLBan (MaBan, TenBan) VALUES ('01', N'Ban Văn Hóa');
INSERT INTO QLBan (MaBan, TenBan) VALUES ('02', N'Ban Thuyền Thông');
INSERT INTO QLBan (MaBan, TenBan) VALUES ('03', N'Ban Lễ Tân');
INSERT INTO QLBan (MaBan, TenBan) VALUES ('04', N'Ban Hậu Cần');
INSERT INTO QLBan (MaBan, TenBan) VALUES ('05', N'Ban An Ninh');
GO

INSERT INTO TinhNguyenVien (MaTNV, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, Lop, MSSV, GMAIL, MaBan, MaTo) VALUES (N'HTX001', N'Trần Lê Quốc Khánh', 0, '2005-06-21', N'Long Xuyên - An Giang', '0776566244', 'DH24PM', 'DPM235431', 'khanh_dpm235431@student.agu.edu.vn', '05', '03');
INSERT INTO TinhNguyenVien (MaTNV, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, Lop, MSSV, GMAIL, MaBan, MaTo) VALUES (N'HTX002', N'Trần Phước Thịnh', 0, '2005-06-21', N'Long Xuyên - An Giang', '0776566244', 'DH24PM', 'DPM235431', 'khanh_dpm235431@student.agu.edu.vn', '04', '01');
INSERT INTO TinhNguyenVien (MaTNV, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, Lop, MSSV, GMAIL, MaBan, MaTo) VALUES (N'HTX003', N'Nguyễn Thị Phương Dung', 1, '2005-09-23', N'Long Xuyên - An Giang', '0776566244', 'DH24PM', 'DPM235431', 'khanh_dpm235431@student.agu.edu.vn', '01', '04');
INSERT INTO TinhNguyenVien (MaTNV, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, Lop, MSSV, GMAIL, MaBan, MaTo) VALUES (N'HTX004', N'Nguyễn Thành Vinh', 0, '2005-05-30', N'Long Xuyên - An Giang', '0776566244', 'DH24PM', 'DPM235431', 'khanh_dpm235431@student.agu.edu.vn', '01', '04');
INSERT INTO TinhNguyenVien (MaTNV, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, Lop, MSSV, GMAIL, MaBan, MaTo) VALUES (N'HTX005', N'Phạm Thị Trúc Hà', 1, '2005-08-22', N'Long Xuyên - An Giang', '0776566244', 'DH24PM', 'DPM235431', 'khanh_dpm235431@student.agu.edu.vn', '02', '05');
INSERT INTO TinhNguyenVien (MaTNV, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, Lop, MSSV, GMAIL, MaBan, MaTo) VALUES (N'HTX006', N'Đổ Thị Tuyết Nhi', 1, '2005-11-04', N'Long Xuyên - An Giang', '0776566244', 'DH24PM', 'DPM235431', 'khanh_dpm235431@student.agu.edu.vn', '03', '03');
INSERT INTO TinhNguyenVien (MaTNV, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, Lop, MSSV, GMAIL, MaBan, MaTo) VALUES (N'HTX007', N'Huỳnh Thị Ngọc Lan', 1, '2005-05-05', N'Long Xuyên - An Giang', '0776566244', 'DH24PM', 'DPM235431', 'khanh_dpm235431@student.agu.edu.vn', '04', '02');
INSERT INTO TinhNguyenVien (MaTNV, HoTen, GioiTinh, NgaySinh, DiaChi, SDT, Lop, MSSV, GMAIL, MaBan, MaTo) VALUES (N'HTX008', N'Mai Dương Nhựt Đông', 0, '2005-06-12', N'Long Xuyên - An Giang', '0776566244', 'DH24PM', 'DPM235431', 'khanh_dpm235431@student.agu.edu.vn', '05', '01');
GO
 
INSERT INTO SuKien (MaSK, TenSK, NgayBatDau, NgayKetThuc, DiaDiem, SoLuong) VALUES (N'SK4', N'Hoạt động tình nguyện mùa hè xanh', '2025-06-10', '2025-06-20', N'Trà Vinh', 50);
INSERT INTO SuKien (MaSK, TenSK, NgayBatDau, NgayKetThuc, DiaDiem, SoLuong) VALUES (N'SK5', N'Hòa Nhịp Con Tim', '2025-03-10', '2025-03-11', N'Mỹ Quý', 50);
INSERT INTO SuKien (MaSK, TenSK, NgayBatDau, NgayKetThuc, DiaDiem, SoLuong) VALUES (N'SK6', N'Thanh Âm Ngày Hạ', '2025-07-16', '2025-07-17', N'Cô Tô', 50);
INSERT INTO SuKien (MaSK, TenSK, NgayBatDau, NgayKetThuc, DiaDiem, SoLuong) VALUES (N'SK7', N'Trăng Về Xứ Lụa', '2025-10-10', '2025-10-11', N'Châu Phong', 50);
GO	

INSERT INTO TaiKhoan (MaTaiKhoan, HoVaTen, TenDangNhap, MatKhau, QuyenHan, GhiChu) VALUES (N'TK01', N'Admin', N'Admin', N'123456', N'admin', N'Quản trị viên');
INSERT INTO TaiKhoan (MaTaiKhoan, HoVaTen, TenDangNhap, MatKhau, QuyenHan, GhiChu) VALUES (N'TK02', N'User', N'User', N'123456', N'user', N'Người dùng');
GO


ALTER TABLE TinhNguyenVien 
ADD CONSTRAINT FK_TinhNguyenVien_QLTo
FOREIGN KEY (MaTo) REFERENCES QLTo(MaTo);
GO

ALTER TABLE TinhNguyenVien 
ADD CONSTRAINT FK_TinhNguyenVien_QLBan
FOREIGN KEY (MaBan) REFERENCES QLBan(MaBan);
GO

ALTER TABLE ChiTietSK
ADD CONSTRAINT FK_ChiTietSK_TNV
FOREIGN KEY (MaTNV) REFERENCES TinhNguyenVien(MaTNV);
GO

ALTER TABLE ChiTietSK
ADD CONSTRAINT FK_ChiTietSK_SK
FOREIGN KEY (MaSK) REFERENCES SuKien(MaSK);
GO

USE master
GO
ALTER DATABASE QLTNV SET  READ_WRITE 
GO

USE QLTNV;

SELECT * FROM TinhNguyenVien
SELECT * FROM QLTo
SELECT * FROM QLBan
SELECT * FROM SuKien
SELECT * FROM ChiTietSK
SELECT * FROM TaiKhoan
