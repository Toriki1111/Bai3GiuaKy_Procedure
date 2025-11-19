-- create DB
CREATE DATABASE QLHangHoa;
GO

USE QLHangHoa;
GO

-- material table
CREATE TABLE DMChatLieu
(
    MaCLieu     CHAR(10)       NOT NULL PRIMARY KEY,
    TenCLieu    NVARCHAR(100)  NOT NULL
);
GO

-- main product table
CREATE TABLE DMHang
(
    MaHang      CHAR(10)        NOT NULL PRIMARY KEY,
    TenHang     NVARCHAR(200)   NOT NULL,
    SoLuong     INT             NOT NULL DEFAULT 0,
    DonGiaNhap  DECIMAL(18,2)   NOT NULL DEFAULT 0,
    DonGiaBan   DECIMAL(18,2)   NOT NULL DEFAULT 0,
    Hinh        NVARCHAR(255)   NULL,
    GhiChu      NVARCHAR(MAX)   NULL,
    MaCLieu     CHAR(10)        NOT NULL,

    CONSTRAINT FK_DMHang_DMChatLieu
        FOREIGN KEY (MaCLieu) REFERENCES DMChatLieu(MaCLieu)
);
GO

INSERT INTO DMChatLieu (MaCLieu, TenCLieu)
VALUES ('CL001', N'Nhựa'),
       ('CL002', N'Gỗ'),
       ('CL003', N'Kim loại');

       -- 4. Tạo tất cả Stored Procedure (dùng CREATE OR ALTER để an toàn)
CREATE OR ALTER PROC sp_GetAllHang
AS
SELECT * FROM DMHang
GO

CREATE OR ALTER PROC sp_GetAllChatLieu
AS
SELECT * FROM DMChatLieu
GO

CREATE OR ALTER PROC sp_InsertHang
    @MaHang CHAR(10), @TenHang NVARCHAR(200), @SoLuong INT,
    @DonGiaNhap DECIMAL(18,2), @DonGiaBan DECIMAL(18,2),
    @Hinh NVARCHAR(255), @GhiChu NVARCHAR(MAX), @MaCLieu CHAR(10)
AS
INSERT INTO DMHang VALUES (@MaHang, @TenHang, @SoLuong, @DonGiaNhap, @DonGiaBan, @Hinh, @GhiChu, @MaCLieu)
GO

CREATE OR ALTER PROC sp_UpdateHang
    @MaHang CHAR(10), @TenHang NVARCHAR(200), @SoLuong INT,
    @DonGiaNhap DECIMAL(18,2), @DonGiaBan DECIMAL(18,2),
    @Hinh NVARCHAR(255), @GhiChu NVARCHAR(MAX), @MaCLieu CHAR(10)
AS
UPDATE DMHang SET 
    TenHang=@TenHang, SoLuong=@SoLuong, DonGiaNhap=@DonGiaNhap,
    DonGiaBan=@DonGiaBan, Hinh=@Hinh, GhiChu=@GhiChu, MaCLieu=@MaCLieu
WHERE MaHang=@MaHang
GO

CREATE OR ALTER PROC sp_DeleteHang @MaHang CHAR(10)
AS
DELETE FROM DMHang WHERE MaHang=@MaHang
GO

CREATE OR ALTER PROC sp_TimKiemHangHoa @TenHang NVARCHAR(200)
AS
SELECT * FROM DMHang WHERE TenHang LIKE @TenHang
GO
