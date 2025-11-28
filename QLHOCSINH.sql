USE [master]
GO
/****** Object:  Database [QLHOCSINH_1_0]    Script Date: 26/11/2025 5:02:39 PM ******/
CREATE DATABASE [QLHOCSINH_1_0]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'QLHOCSINH_1_0', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\QLHOCSINH_1_0.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'QLHOCSINH_1_0_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\QLHOCSINH_1_0_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [QLHOCSINH_1_0] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [QLHOCSINH_1_0].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [QLHOCSINH_1_0] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET ARITHABORT OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET  ENABLE_BROKER 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET  MULTI_USER 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [QLHOCSINH_1_0] SET DB_CHAINING OFF 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [QLHOCSINH_1_0] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [QLHOCSINH_1_0] SET QUERY_STORE = ON
GO
ALTER DATABASE [QLHOCSINH_1_0] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [QLHOCSINH_1_0]
GO
/****** Object:  Table [dbo].[DanhGiaGV]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DanhGiaGV](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MaHS_Gui] [nvarchar](10) NULL,
	[MaGV_Nhan] [nvarchar](10) NULL,
	[NgayGui] [datetime] NULL,
	[NoiDung] [nvarchar](max) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DIEM]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DIEM](
	[MaHS] [nvarchar](10) NOT NULL,
	[MaMon] [nvarchar](10) NOT NULL,
	[HocKy] [int] NOT NULL,
	[NamHoc] [nvarchar](20) NULL,
	[DiemTX1] [float] NULL,
	[DiemTX2] [float] NULL,
	[DiemTX3] [float] NULL,
	[DiemTX4] [float] NULL,
	[DiemGK] [float] NULL,
	[DiemCK] [float] NULL,
	[TBCN] [float] NULL,
	[TBM]  AS (CONVERT([decimal](10,1),round((((((isnull([DiemTX1],(0))+isnull([DiemTX2],(0)))+isnull([DiemTX3],(0)))+isnull([DiemTX4],(0)))+isnull([DiemGK],(0))*(2))+isnull([DiemCK],(0))*(3))/nullif(((((case when [DiemTX1] IS NOT NULL then (1) else (0) end+case when [DiemTX2] IS NOT NULL then (1) else (0) end)+case when [DiemTX3] IS NOT NULL then (1) else (0) end)+case when [DiemTX4] IS NOT NULL then (1) else (0) end)+case when [DiemGK] IS NOT NULL then (2) else (0) end)+case when [DiemCK] IS NOT NULL then (3) else (0) end,(0)),(1)))),
PRIMARY KEY CLUSTERED 
(
	[MaHS] ASC,
	[MaMon] ASC,
	[HocKy] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GiaoVien]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GiaoVien](
	[MaGV] [nvarchar](10) NOT NULL,
	[HoTen] [nvarchar](50) NULL,
	[GioiTinh] [nvarchar](5) NULL,
	[NgaySinh] [date] NULL,
	[MonGiangDay] [nvarchar](50) NOT NULL,
	[SoDienThoai] [nvarchar](15) NULL,
	[Email] [nvarchar](100) NULL,
	[VaiTro] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaGV] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GIAOVIEN_MONHOC]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GIAOVIEN_MONHOC](
	[MaGV] [nvarchar](10) NOT NULL,
	[MaMon] [nvarchar](10) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaGV] ASC,
	[MaMon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GVBM_NhanXet]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GVBM_NhanXet](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MaHS] [nvarchar](10) NOT NULL,
	[MaGV] [nvarchar](10) NOT NULL,
	[MaMon] [nvarchar](10) NOT NULL,
	[NoiDung] [nvarchar](max) NULL,
	[NgayTao] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HOCSINH]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HOCSINH](
	[MaHS] [nvarchar](10) NOT NULL,
	[Ho] [nvarchar](30) NULL,
	[TenLot] [nvarchar](30) NULL,
	[Ten] [nvarchar](20) NULL,
	[HoTen]  AS (ltrim(rtrim((([Ho]+' ')+isnull([TenLot]+' ',''))+[Ten]))) PERSISTED,
	[GioiTinh] [nvarchar](5) NULL,
	[NgaySinh] [date] NULL,
	[Lop] [nvarchar](10) NULL,
	[DiemTBCN] [float] NULL,
	[XepLoai] [nvarchar](20) NULL,
	[TinhTrang] [nvarchar](20) NULL,
	[NhanXet] [nvarchar](max) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaHS] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[KhieuNai]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[KhieuNai](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MaHS] [nvarchar](10) NULL,
	[MaGV_Nhan] [nvarchar](10) NULL,
	[LoaiKhieuNai] [nvarchar](50) NULL,
	[NoiDung] [nvarchar](max) NULL,
	[NgayGui] [datetime] NULL,
	[DaXem] [bit] NULL,
	[DaXoaGV] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[KHOANPHI]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[KHOANPHI](
	[MaHS] [nvarchar](10) NOT NULL,
	[NamHoc] [nvarchar](20) NOT NULL,
	[DaDong_HocPhi] [bit] NULL,
	[DaDong_BHYT] [bit] NULL,
	[DaDong_BHTN] [bit] NULL,
	[Thang_BHYT] [int] NULL,
	[Muc_BHTN] [int] NULL,
	[HocPhi]  AS (case when [DaDong_HocPhi]=(1) then (600000) else (0) end) PERSISTED NOT NULL,
	[BHYT]  AS (case when [DaDong_BHYT]=(1) AND [Thang_BHYT]=(3) then (158000) when [DaDong_BHYT]=(1) AND [Thang_BHYT]=(6) then (316000) when [DaDong_BHYT]=(1) AND [Thang_BHYT]=(12) then (632000) else (0) end) PERSISTED NOT NULL,
	[BHTN]  AS (case when [DaDong_BHTN]=(1) AND [Muc_BHTN]=(1) then (110000) when [DaDong_BHTN]=(1) AND [Muc_BHTN]=(2) then (165000) when [DaDong_BHTN]=(1) AND [Muc_BHTN]=(3) then (220000) when [DaDong_BHTN]=(1) AND [Muc_BHTN]=(4) then (275000) else (0) end) PERSISTED NOT NULL,
	[TongTien]  AS ((isnull(case when [DaDong_HocPhi]=(1) then (600000) else (0) end,(0))+isnull(case when [DaDong_BHYT]=(1) AND [Thang_BHYT]=(3) then (158000) when [DaDong_BHYT]=(1) AND [Thang_BHYT]=(6) then (316000) when [DaDong_BHYT]=(1) AND [Thang_BHYT]=(12) then (632000) else (0) end,(0)))+isnull(case when [DaDong_BHTN]=(1) AND [Muc_BHTN]=(1) then (110000) when [DaDong_BHTN]=(1) AND [Muc_BHTN]=(2) then (165000) when [DaDong_BHTN]=(1) AND [Muc_BHTN]=(3) then (220000) when [DaDong_BHTN]=(1) AND [Muc_BHTN]=(4) then (275000) else (0) end,(0))) PERSISTED,
	[NgayDong] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaHS] ASC,
	[NamHoc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LICHSU_SUA]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LICHSU_SUA](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[NguoiSua] [nvarchar](50) NOT NULL,
	[ThoiGian] [datetime] NOT NULL,
	[NoiDung] [nvarchar](500) NOT NULL,
	[MaHS] [nvarchar](10) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LOP]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LOP](
	[MaLop] [nvarchar](10) NOT NULL,
	[TenLop] [nvarchar](50) NULL,
	[NamHoc] [nvarchar](20) NULL,
	[GVCN] [nvarchar](10) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLop] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MONHOC]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MONHOC](
	[MaMon] [nvarchar](10) NOT NULL,
	[TenMon] [nvarchar](50) NULL,
	[SoTiet] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaMon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TAIKHOAN]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TAIKHOAN](
	[TenDangNhap] [nvarchar](50) NOT NULL,
	[MatKhau] [nvarchar](100) NULL,
	[VaiTro] [nvarchar](20) NULL,
	[MaLienKet] [nvarchar](10) NULL,
	[TrangThai] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[TenDangNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[THOIKHOABIEU]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[THOIKHOABIEU](
	[MaLop] [nvarchar](10) NOT NULL,
	[Thu] [nvarchar](10) NOT NULL,
	[Tiet] [int] NOT NULL,
	[Buoi] [nvarchar](10) NOT NULL,
	[MaMon] [nvarchar](10) NOT NULL,
	[MaGV] [nvarchar](10) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLop] ASC,
	[Thu] ASC,
	[Tiet] ASC,
	[Buoi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThongBao]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThongBao](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[TieuDe] [nvarchar](200) NOT NULL,
	[NoiDung] [nvarchar](max) NOT NULL,
	[NgayDang] [date] NULL,
	[DoiTuongNhan] [varchar](10) NULL,
	[LoaiTB] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThongBao_DaXoa]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThongBao_DaXoa](
	[ID_TB] [int] NOT NULL,
	[MaHS] [nvarchar](20) NOT NULL,
 CONSTRAINT [PK_TB_DX] PRIMARY KEY CLUSTERED 
(
	[ID_TB] ASC,
	[MaHS] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThongBaoHocSinh]    Script Date: 26/11/2025 5:02:39 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThongBaoHocSinh](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MaHS] [nvarchar](10) NULL,
	[NoiDung] [nvarchar](max) NULL,
	[Loai] [nvarchar](20) NULL,
	[DaXem] [bit] NULL,
	[NgayTao] [datetime] NULL,
	[TieuDe] [nvarchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[DanhGiaGV] ON 
GO
INSERT [dbo].[DanhGiaGV] ([ID], [MaHS_Gui], [MaGV_Nhan], [NgayGui], [NoiDung]) VALUES (1, N'HS002', N'GV001', CAST(N'2025-11-17T14:09:25.730' AS DateTime), N'hay
')
GO
SET IDENTITY_INSERT [dbo].[DanhGiaGV] OFF
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH01', 1, N'2024-2025', 9, 9, 8, 8, 8.5, 9, 8.5)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH01', 2, N'2024-2025', 8.5, 9, 8, 9, 8.5, 7.8, 8.5)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH02', 1, N'2024-2025', 8, 9, 8, 7.5, 6.8, 7.5, 7.7)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH02', 2, N'2024-2025', 7, 7.5, 8, 9, 7.5, 8, 7.7)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH03', 1, N'2024-2025', 9, 8.5, 9, 9, 8.5, 9.3, 8.9)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH03', 2, N'2024-2025', 9, 9, 8.5, 9, 9, 8.8, 8.9)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH04', 1, N'2024-2025', 9, 8.5, NULL, NULL, 8.8, 9.2, 8.65)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH04', 2, N'2024-2025', 9, 9, NULL, NULL, 8, 8, 8.65)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH05', 1, N'2024-2025', 7, 8, NULL, NULL, 8.5, 8.3, 8.05)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH05', 2, N'2024-2025', 8, 8, NULL, NULL, 8, 8, 8.05)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH06', 1, N'2024-2025', 7, 8, NULL, NULL, 8.6, 8.4, 8.15)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH06', 2, N'2024-2025', 7, 8, NULL, NULL, 9, 8, 8.15)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH07', 1, N'2024-2025', 8, 9, 9, NULL, 7.5, 9.3, 9.1)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH07', 2, N'2024-2025', 8, 9, 10, NULL, 10, 10, 9.1)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH08', 1, N'2024-2025', 8, 8, 9.5, NULL, 8.3, 8.5, 8.75)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH08', 2, N'2024-2025', 9, 9, 10, NULL, 9, 9, 8.75)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH09', 1, N'2024-2025', 9, 9, 8, NULL, 7.8, 8.2, 8.35)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH09', 2, N'2024-2025', 8, 9, 8, NULL, 9, 8, 8.35)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH10', 1, N'2024-2025', 7, 9, NULL, NULL, 9, 9, 8.55)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH10', 2, N'2024-2025', 8, 6, NULL, NULL, 9, 9, 8.55)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH11', 1, N'2024-2025', 9, 9, NULL, NULL, 8, 9.5, 8.35)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS001', N'MH11', 2, N'2024-2025', 8, 7, NULL, NULL, 7, 8.5, 8.35)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'CC', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'CC', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH01', 1, N'2024-2025', 8, 8, 9, 7, 7.8, 7.3, 7.45)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH01', 2, N'2024-2025', 7, 7.5, 7, 7, 7.5, 7, 7.45)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH02', 1, N'2024-2025', 7.5, 7, 8, 7, 7.5, 8.8, 7.9)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH02', 2, N'2024-2025', 8, 7.5, 7, 8, 8.5, 8, 7.9)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH03', 1, N'2024-2025', 8, 8.5, 8, 8, 8.8, 9.3, 8.45)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH03', 2, N'2024-2025', 8, 8, 8, 8, 7.8, 8.8, 8.45)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH04', 1, N'2024-2025', 9, 8, NULL, NULL, 8, 8, 8.25)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH04', 2, N'2024-2025', 8, 8.5, NULL, NULL, 9, 8, 8.25)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH05', 1, N'2024-2025', 7, 7, NULL, NULL, 8, 8, 7.9)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH05', 2, N'2024-2025', 8, 8, NULL, NULL, 7, 9, 7.9)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH06', 1, N'2024-2025', 7.5, 8.5, NULL, NULL, 9, 7.8, 8.35)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH06', 2, N'2024-2025', 9, 9, NULL, NULL, 8, 8.5, 8.35)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH07', 1, N'2024-2025', 9, 10, 9, NULL, 8.8, 9.5, 9.3)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH07', 2, N'2024-2025', 9, 9, 9, NULL, 8.8, 9.8, 9.3)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH08', 1, N'2024-2025', 8.5, 9, 10, NULL, 10, 9.8, 9.3)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH08', 2, N'2024-2025', 9, 9, 8, NULL, 9.5, 9, 9.3)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH09', 1, N'2024-2025', 7, 6.5, 8, NULL, 9.3, 8.5, 8.25)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH09', 2, N'2024-2025', 8, 8, 10, NULL, 8, 8, 8.25)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH10', 1, N'2024-2025', 7.5, 8, NULL, NULL, 9, 9, 8.65)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH10', 2, N'2024-2025', 8, 8, NULL, NULL, 9, 9, 8.65)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH11', 1, N'2024-2025', 8.5, 7, NULL, NULL, 9, 9, 8.8)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'MH11', 2, N'2024-2025', 9, 9, NULL, NULL, 9, 9, 8.8)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'SHCN', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS002', N'SHCN', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH01', 1, N'2024-2025', 9, 7, 8, 8, 8, 7, 7.95)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH01', 2, N'2024-2025', 6, 9, 9, 7, 8, 9, 7.95)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH02', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH02', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH03', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH03', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH04', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH04', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH05', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH05', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH06', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH06', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH07', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH07', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH08', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH08', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH09', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH09', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH10', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH10', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH11', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS003', N'MH11', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH01', 1, N'2024-2025', 8, 7, 7.5, 8, 8, 9, 8.3)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH01', 2, N'2024-2025', 8, 8.5, 8, 7, 9, 8.8, 8.3)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH02', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH02', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH03', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH03', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH04', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH04', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH05', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH05', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH06', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH06', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH07', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH07', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH08', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH08', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH09', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH09', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH10', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH10', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH11', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS004', N'MH11', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH01', 1, N'2024-2025', 6, 6.5, 7, 8, 8, 7.5, 7.55)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH01', 2, N'2024-2025', 8, 7, 9, 8.5, 7, 8, 7.55)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH02', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH02', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH03', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH03', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH04', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH04', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH05', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH05', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH06', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH06', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH07', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH07', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH08', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH08', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH09', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH09', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH10', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH10', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH11', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS005', N'MH11', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH01', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH01', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH02', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH02', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH03', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH03', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH04', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH04', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH05', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH05', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH06', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH06', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH07', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH07', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH08', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH08', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH09', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH09', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH10', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH10', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH11', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS006', N'MH11', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH01', 1, N'2024-2025', 9, 9, 9, 9, 9, 9, 8.6)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH01', 2, N'2024-2025', 7, 8.5, 9, 7, 8, 8.8, 8.6)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH02', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH02', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH03', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH03', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH04', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH04', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH05', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH05', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH06', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH06', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH07', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH07', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH08', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH08', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH09', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH09', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH10', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH10', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH11', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS007', N'MH11', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH01', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH01', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH02', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH02', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH03', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH03', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH04', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH04', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH05', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH05', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH06', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH06', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH07', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH07', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH08', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH08', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH09', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH09', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH10', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH10', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH11', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS008', N'MH11', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH01', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH01', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH02', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH02', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH03', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH03', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH04', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH04', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH05', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH05', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH06', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH06', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH07', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH07', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH08', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH08', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH09', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH09', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH10', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH10', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH11', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS009', N'MH11', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'CC', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'CC', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH01', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH01', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH02', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH02', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH03', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH03', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH04', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH04', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH05', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH05', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH06', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH06', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH07', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH07', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH08', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH08', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH09', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH09', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH10', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH10', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH11', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'MH11', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'SHCN', 1, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[DIEM] ([MaHS], [MaMon], [HocKy], [NamHoc], [DiemTX1], [DiemTX2], [DiemTX3], [DiemTX4], [DiemGK], [DiemCK], [TBCN]) VALUES (N'HS010', N'SHCN', 2, N'2024-2025', NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV001', N'Trần Thị Bình', N'Nữ', CAST(N'1985-06-22' AS Date), N'Toán', N'0912345684', N'binhtoan@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV002', N'Lê Quốc Cường', N'Nam', CAST(N'1982-09-10' AS Date), N'Ngữ văn', N'0987654321', N'cuongvan@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV003', N'Phạm Thị Dung', N'Nữ', CAST(N'1988-12-05' AS Date), N'Tiếng Anh', N'0901122334', N'dunganh@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV004', N'Đỗ Minh Đức', N'Nam', CAST(N'1979-07-28' AS Date), N'MH04', N'0903456785', N'ducgdcd@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV005', N'Ngô Thanh Hà', N'Nữ', CAST(N'1990-02-19' AS Date), N'Lịch sử', N'0912456782', N'hasu@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV006', N'Bùi Văn Hùng', N'Nam', CAST(N'1984-05-09' AS Date), N'Địa lí', N'0932567893', N'hungdia@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV007', N'Vũ Thị Hạnh', N'Nữ', CAST(N'1991-11-25' AS Date), N'Vật lí', N'0943678904', N'hanhly@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV008', N'Phan Hoàng Long', N'Nam', CAST(N'1987-04-12' AS Date), N'Hóa học', N'0954789015', N'longhoa@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV009', N'Tạ Thị Mai', N'Nữ', CAST(N'1993-01-30' AS Date), N'Sinh học', N'0965890126', N'maisinh@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV010', N'Hoàng Văn Nam', N'Nam', CAST(N'1981-08-17' AS Date), N'Tin học', N'0976901237', N'namtin@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV011', N'Lưu Thị Hòa', N'Nữ', CAST(N'1989-09-09' AS Date), N'Công nghệ', N'0987012348', N'hoa.cn@thpt.edu.vn', N'GVBM')
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV012', N'Phạm Thị Trâm', N'Nữ', CAST(N'1995-06-13' AS Date), N'MH03', N'0986547532', N'tramanh@thpt.edu.vn', NULL)
GO
INSERT [dbo].[GiaoVien] ([MaGV], [HoTen], [GioiTinh], [NgaySinh], [MonGiangDay], [SoDienThoai], [Email], [VaiTro]) VALUES (N'GV999', N'Nhà trường', N'Nam', CAST(N'1990-01-01' AS Date), N'Không', N'0971671834', N'admin@school.edu.vn', N'ADMIN')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV001', N'MH01')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV002', N'MH02')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV003', N'MH03')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV004', N'MH04')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV005', N'MH05')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV006', N'MH06')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV007', N'MH07')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV008', N'MH08')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV009', N'MH09')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV010', N'MH10')
GO
INSERT [dbo].[GIAOVIEN_MONHOC] ([MaGV], [MaMon]) VALUES (N'GV011', N'MH11')
GO
SET IDENTITY_INSERT [dbo].[GVBM_NhanXet] ON 
GO
INSERT [dbo].[GVBM_NhanXet] ([ID], [MaHS], [MaGV], [MaMon], [NoiDung], [NgayTao]) VALUES (1, N'HS007', N'gv001', N'MH01', N'giỏi
', CAST(N'2025-11-23T11:09:46.490' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[GVBM_NhanXet] OFF
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS001', N'Nguyễn', N'Minh', N'Anh', N'Nữ', CAST(N'2010-12-22' AS Date), N'10A1', 8.45, N'Giỏi', N'Đang học', N'giỏi
')
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS002', N'Trần', N'Thị', N'Bích', N'Nữ', CAST(N'2010-08-22' AS Date), N'10A1', 8.39, N'Giỏi', N'Đang học', NULL)
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS003', N'Lê', N'Quốc', N'Cường', N'Nam', CAST(N'2010-03-30' AS Date), N'10A2', NULL, N'', N'Đang học', NULL)
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS004', N'Phạm', N'Thị', N'Dung', N'Nữ', CAST(N'2009-12-05' AS Date), N'11A1', NULL, N'', N'Đang học', NULL)
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS005', N'Đỗ', N'Minh', N'Đức', N'Nam', CAST(N'2009-07-28' AS Date), N'11A2', NULL, N'', N'Đang học', NULL)
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS006', N'Ngô', N'Thị', N'Hà', N'Nữ', CAST(N'2008-02-19' AS Date), N'12A1', NULL, N'', N'Đang học', NULL)
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS007', N'Đặng', N'Nguyễn Thiên', N'Thanh', N'Nữ', CAST(N'2009-04-09' AS Date), N'11A2', NULL, NULL, N'Đang học', NULL)
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS008', N'Lê', N'Thanh', N'Hòa', N'Nam', CAST(N'2008-12-17' AS Date), N'12A2', NULL, NULL, N'Đang học', NULL)
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS009', N'Bùi', N'Thị Ngọc', N'Lợi', N'Nữ', CAST(N'2008-03-23' AS Date), N'12A1', NULL, N'', N'Đang học', NULL)
GO
INSERT [dbo].[HOCSINH] ([MaHS], [Ho], [TenLot], [Ten], [GioiTinh], [NgaySinh], [Lop], [DiemTBCN], [XepLoai], [TinhTrang], [NhanXet]) VALUES (N'HS010', N'Đặng', N'Kim', N'Khuê', N'Nữ', CAST(N'2008-08-09' AS Date), N'12A2', NULL, NULL, N'Đang học', NULL)
GO
SET IDENTITY_INSERT [dbo].[KhieuNai] ON 
GO
INSERT [dbo].[KhieuNai] ([ID], [MaHS], [MaGV_Nhan], [LoaiKhieuNai], [NoiDung], [NgayGui], [DaXem], [DaXoaGV]) VALUES (1, N'HS001', N'GV001', N'Điểm', N'điểm
', CAST(N'2025-11-17T15:19:17.060' AS DateTime), 1, 1)
GO
INSERT [dbo].[KhieuNai] ([ID], [MaHS], [MaGV_Nhan], [LoaiKhieuNai], [NoiDung], [NgayGui], [DaXem], [DaXoaGV]) VALUES (2, N'hs001', N'GV001', N'Học phí', N'đã đóng BHTN 6 tháng', CAST(N'2025-11-23T14:56:30.453' AS DateTime), 1, 1)
GO
INSERT [dbo].[KhieuNai] ([ID], [MaHS], [MaGV_Nhan], [LoaiKhieuNai], [NoiDung], [NgayGui], [DaXem], [DaXoaGV]) VALUES (3, N'hs001', N'GV001', N'Điểm', N'Điểm TX1 HK1 9
', CAST(N'2025-11-25T22:43:36.407' AS DateTime), 1, 0)
GO
SET IDENTITY_INSERT [dbo].[KhieuNai] OFF
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS001', N'2024-2025', 1, 1, 1, 3, 1, CAST(N'2025-11-16T14:25:38.287' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS002', N'2024-2025', 1, 0, 1, NULL, 3, CAST(N'2025-11-16T15:25:11.500' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS003', N'2024-2025', 0, 0, 1, NULL, 1, CAST(N'2025-11-16T15:25:21.227' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS004', N'2024-2025', 1, 0, 1, NULL, 3, CAST(N'2025-11-16T15:25:56.417' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS005', N'2024-2025', 0, 1, 0, 3, NULL, CAST(N'2025-11-16T15:25:27.390' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS006', N'2024-2025', 1, 1, 1, 12, 4, CAST(N'2025-11-16T15:25:39.580' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS007', N'2024-2025', 0, 1, 1, 3, 3, CAST(N'2025-11-16T15:44:10.837' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS008', N'2024-2025', 1, 1, 0, 6, NULL, CAST(N'2025-11-16T15:25:46.523' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS009', N'2024-2025', 1, 1, 0, 6, NULL, CAST(N'2025-11-16T15:24:14.820' AS DateTime))
GO
INSERT [dbo].[KHOANPHI] ([MaHS], [NamHoc], [DaDong_HocPhi], [DaDong_BHYT], [DaDong_BHTN], [Thang_BHYT], [Muc_BHTN], [NgayDong]) VALUES (N'HS010', N'2024-2025', 1, 0, 1, NULL, 2, CAST(N'2025-11-25T11:11:20.520' AS DateTime))
GO
INSERT [dbo].[LOP] ([MaLop], [TenLop], [NamHoc], [GVCN]) VALUES (N'10A1', N'10A1', N'2024-2025', N'GV001')
GO
INSERT [dbo].[LOP] ([MaLop], [TenLop], [NamHoc], [GVCN]) VALUES (N'10A2', N'10A2', N'2024-2025', N'GV004')
GO
INSERT [dbo].[LOP] ([MaLop], [TenLop], [NamHoc], [GVCN]) VALUES (N'11A1', N'11A1', N'2024-2025', N'GV006')
GO
INSERT [dbo].[LOP] ([MaLop], [TenLop], [NamHoc], [GVCN]) VALUES (N'11A2', N'11A2', N'2024-2025', N'GV007')
GO
INSERT [dbo].[LOP] ([MaLop], [TenLop], [NamHoc], [GVCN]) VALUES (N'12A1', N'12A1', N'2024-2025', N'GV009')
GO
INSERT [dbo].[LOP] ([MaLop], [TenLop], [NamHoc], [GVCN]) VALUES (N'12A2', N'12A2', N'2024-2025', N'GV010')
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'CC', N'Chào cờ', 0)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH01', N'Toán', 35)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH02', N'Ngữ văn', 30)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH03', N'Tiếng Anh', 32)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH04', N'Giáo dục công dân', 20)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH05', N'Lịch sử', 25)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH06', N'Địa lí', 25)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH07', N'Vật lí', 30)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH08', N'Hóa học', 30)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH09', N'Sinh học', 28)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH10', N'Tin học', 20)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'MH11', N'Công nghệ', 22)
GO
INSERT [dbo].[MONHOC] ([MaMon], [TenMon], [SoTiet]) VALUES (N'SHCN', N'Sinh hoạt CN', 0)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'admin', N'admin123', N'ADMIN', N'GV999', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV001', N'GV001123', N'GVBM', N'GV001', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV002', N'GV002123', N'GVBM', N'GV002', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV003', N'GV003123', N'GVBM', N'GV003', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV004', N'GV004123', N'GVBM', N'GV004', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV005', N'GV005123', N'GVBM', N'GV005', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV006', N'GV006123', N'GVBM', N'GV006', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV007', N'GV007123', N'GVBM', N'GV007', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV008', N'GV008123', N'GVBM', N'GV008', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV009', N'GV009123', N'GVBM', N'GV009', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV010', N'GV010123', N'GVBM', N'GV010', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV011', N'GV011123', N'GVBM', N'GV011', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV012', N'GV012123', NULL, N'GV012', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'GV999', N'GV999123', N'ADMIN', N'GV999', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS001', N'HS001123', N'HOCSINH', N'HS001', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS002', N'HS002123', N'HOCSINH', N'HS002', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS003', N'HS003123', N'HOCSINH', N'HS003', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS004', N'HS004123', N'HOCSINH', N'HS004', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS005', N'HS005123', N'HOCSINH', N'HS005', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS006', N'HS006123', N'HOCSINH', N'HS006', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS007', N'HS007123', N'HOCSINH', N'HS007', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS008', N'HS008123', N'HOCSINH', N'HS008', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS009', N'HS009123', N'HOCSINH', N'HS009', 1)
GO
INSERT [dbo].[TAIKHOAN] ([TenDangNhap], [MatKhau], [VaiTro], [MaLienKet], [TrangThai]) VALUES (N'HS010', N'HS010123', N'HOCSINH', N'HS010', 1)
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 2', 1, N'Chiều', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 2', 2, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 2', 3, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 2', 4, N'Chiều', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 2', 5, N'Chiều', N'CC', N'GV999')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 3', 1, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 3', 2, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 3', 3, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 3', 4, N'Chiều', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 3', 5, N'Chiều', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 4', 1, N'Chiều', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 4', 2, N'Chiều', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 4', 3, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 4', 4, N'Chiều', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 4', 5, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 5', 1, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 5', 2, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 5', 3, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 5', 4, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 5', 5, N'Chiều', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 6', 1, N'Chiều', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 6', 2, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 6', 3, N'Chiều', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 6', 4, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 6', 5, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 7', 1, N'Chiều', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 7', 2, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 7', 3, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A1', N'Thứ 7', 4, N'Chiều', N'SHCN', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 2', 1, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 2', 2, N'Chiều', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 2', 3, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 2', 4, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 2', 5, N'Chiều', N'CC', N'GV999')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 3', 1, N'Chiều', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 3', 2, N'Chiều', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 3', 3, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 3', 4, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 3', 5, N'Chiều', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 4', 1, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 4', 2, N'Chiều', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 4', 3, N'Chiều', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 4', 4, N'Chiều', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 4', 5, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 5', 1, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 5', 2, N'Chiều', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 5', 3, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 5', 4, N'Chiều', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 5', 5, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 6', 1, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 6', 2, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 6', 3, N'Chiều', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 6', 4, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 6', 5, N'Chiều', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 7', 1, N'Chiều', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 7', 2, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 7', 3, N'Chiều', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'10A2', N'Thứ 7', 4, N'Chiều', N'SHCN', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 2', 1, N'Chiều', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 2', 1, N'Sáng', N'CC', N'GV999')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 2', 2, N'Chiều', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 2', 2, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 2', 3, N'Sáng', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 2', 4, N'Sáng', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 2', 5, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 3', 1, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 3', 1, N'Sáng', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 3', 2, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 3', 2, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 3', 3, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 3', 4, N'Sáng', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 3', 5, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 4', 1, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 4', 2, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 4', 3, N'Sáng', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 4', 4, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 4', 5, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 5', 1, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 5', 2, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 5', 3, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 5', 4, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 5', 5, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 6', 1, N'Sáng', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 6', 2, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 6', 3, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 6', 4, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 6', 5, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 7', 1, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 7', 2, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 7', 3, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A1', N'Thứ 7', 4, N'Sáng', N'SHCN', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 2', 1, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 2', 1, N'Sáng', N'CC', N'GV999')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 2', 2, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 2', 2, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 2', 3, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 2', 4, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 2', 5, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 3', 1, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 3', 1, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 3', 2, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 3', 2, N'Sáng', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 3', 3, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 3', 4, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 3', 5, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 4', 1, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 4', 2, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 4', 3, N'Sáng', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 4', 4, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 4', 5, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 5', 1, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 5', 2, N'Sáng', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 5', 3, N'Sáng', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 5', 4, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 5', 5, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 6', 1, N'Sáng', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 6', 2, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 6', 3, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 6', 4, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 6', 5, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 7', 1, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 7', 2, N'Sáng', N'MH10', N'GV010')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 7', 3, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'11A2', N'Thứ 7', 4, N'Sáng', N'SHCN', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 2', 1, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 2', 1, N'Sáng', N'CC', N'GV999')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 2', 2, N'Chiều', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 2', 2, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 2', 3, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 2', 4, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 2', 5, N'Sáng', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 3', 1, N'Chiều', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 3', 1, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 3', 2, N'Chiều', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 3', 2, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 3', 3, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 3', 4, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 3', 5, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 4', 1, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 4', 1, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 4', 2, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 4', 2, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 4', 3, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 4', 4, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 4', 5, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 5', 1, N'Chiều', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 5', 1, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 5', 2, N'Chiều', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 5', 2, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 5', 3, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 5', 4, N'Sáng', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 5', 5, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 6', 1, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 6', 2, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 6', 3, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 6', 4, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 6', 5, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 7', 1, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 7', 2, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 7', 3, N'Sáng', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A1', N'Thứ 7', 4, N'Sáng', N'SHCN', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 2', 1, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 2', 1, N'Sáng', N'CC', N'GV999')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 2', 2, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 2', 2, N'Sáng', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 2', 3, N'Sáng', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 2', 4, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 2', 5, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 3', 1, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 3', 1, N'Sáng', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 3', 2, N'Chiều', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 3', 2, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 3', 3, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 3', 4, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 3', 5, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 4', 1, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 4', 1, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 4', 2, N'Chiều', N'MH01', N'GV001')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 4', 2, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 4', 3, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 4', 4, N'Sáng', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 4', 5, N'Sáng', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 5', 1, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 5', 1, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 5', 2, N'Chiều', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 5', 2, N'Sáng', N'MH08', N'GV008')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 5', 3, N'Sáng', N'MH03', N'GV003')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 5', 4, N'Sáng', N'MH06', N'GV006')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 5', 5, N'Sáng', N'MH09', N'GV009')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 6', 1, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 6', 2, N'Sáng', N'MH11', N'GV011')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 6', 3, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 6', 4, N'Sáng', N'MH05', N'GV005')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 6', 5, N'Sáng', N'MH04', N'GV004')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 7', 1, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 7', 2, N'Sáng', N'MH02', N'GV002')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 7', 3, N'Sáng', N'MH07', N'GV007')
GO
INSERT [dbo].[THOIKHOABIEU] ([MaLop], [Thu], [Tiet], [Buoi], [MaMon], [MaGV]) VALUES (N'12A2', N'Thứ 7', 4, N'Sáng', N'SHCN', N'GV010')
GO
SET IDENTITY_INSERT [dbo].[ThongBao] ON 
GO
INSERT [dbo].[ThongBao] ([ID], [TieuDe], [NoiDung], [NgayDang], [DoiTuongNhan], [LoaiTB]) VALUES (2, N'Lịch nghỉ lễ', N'Thông báo nghỉ lễ:\n- Nghỉ từ 30/12 đến hết 02/01.\n- Chúc các thầy cô và gia đình một kỳ nghỉ vui vẻ!', CAST(N'2025-11-14' AS Date), NULL, NULL)
GO
INSERT [dbo].[ThongBao] ([ID], [TieuDe], [NoiDung], [NgayDang], [DoiTuongNhan], [LoaiTB]) VALUES (3, N'Thông báo', N'nghỉ lễ', CAST(N'2025-11-24' AS Date), N'GV', N'Thông báo Chung')
GO
INSERT [dbo].[ThongBao] ([ID], [TieuDe], [NoiDung], [NgayDang], [DoiTuongNhan], [LoaiTB]) VALUES (4, N'Thông báo', N'Nghỉ ', CAST(N'2025-11-25' AS Date), N'HS', N'Thông báo Chung')
GO
SET IDENTITY_INSERT [dbo].[ThongBao] OFF
GO
INSERT [dbo].[ThongBao_DaXoa] ([ID_TB], [MaHS]) VALUES (2, N'hs001')
GO
INSERT [dbo].[ThongBao_DaXoa] ([ID_TB], [MaHS]) VALUES (3, N'hs001')
GO
SET IDENTITY_INSERT [dbo].[ThongBaoHocSinh] ON 
GO
INSERT [dbo].[ThongBaoHocSinh] ([ID], [MaHS], [NoiDung], [Loai], [DaXem], [NgayTao], [TieuDe]) VALUES (1, N'HS001', N'Tình trạng khoản phí của bạn vừa được GVCN cập nhật. Vui lòng kiểm tra lại chi tiết phí.', N'Phi', 1, CAST(N'2025-11-25T13:22:21.510' AS DateTime), N'CẬP NHẬT KHOẢN PHÍ')
GO
INSERT [dbo].[ThongBaoHocSinh] ([ID], [MaHS], [NoiDung], [Loai], [DaXem], [NgayTao], [TieuDe]) VALUES (2, N'HS001', N'Hồ sơ điểm của bạn vừa được cập nhật. Vui lòng kiểm tra lại bảng điểm chi tiết.', N'Diem', 1, CAST(N'2025-11-25T13:22:40.360' AS DateTime), N'CẬP NHẬT ĐIỂM HỌC KỲ')
GO
INSERT [dbo].[ThongBaoHocSinh] ([ID], [MaHS], [NoiDung], [Loai], [DaXem], [NgayTao], [TieuDe]) VALUES (3, N'HS001', N'Hồ sơ điểm của bạn vừa được cập nhật. Vui lòng kiểm tra lại bảng điểm chi tiết.', N'Diem', 1, CAST(N'2025-11-25T22:44:17.633' AS DateTime), N'CẬP NHẬT ĐIỂM HỌC KỲ')
GO
SET IDENTITY_INSERT [dbo].[ThongBaoHocSinh] OFF
GO
ALTER TABLE [dbo].[DanhGiaGV] ADD  DEFAULT (getdate()) FOR [NgayGui]
GO
ALTER TABLE [dbo].[GVBM_NhanXet] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[KhieuNai] ADD  DEFAULT (getdate()) FOR [NgayGui]
GO
ALTER TABLE [dbo].[KhieuNai] ADD  DEFAULT ((0)) FOR [DaXem]
GO
ALTER TABLE [dbo].[KhieuNai] ADD  DEFAULT ((0)) FOR [DaXoaGV]
GO
ALTER TABLE [dbo].[LICHSU_SUA] ADD  DEFAULT (getdate()) FOR [ThoiGian]
GO
ALTER TABLE [dbo].[TAIKHOAN] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[ThongBao] ADD  DEFAULT (getdate()) FOR [NgayDang]
GO
ALTER TABLE [dbo].[ThongBaoHocSinh] ADD  DEFAULT ('Chung') FOR [Loai]
GO
ALTER TABLE [dbo].[ThongBaoHocSinh] ADD  DEFAULT ((0)) FOR [DaXem]
GO
ALTER TABLE [dbo].[ThongBaoHocSinh] ADD  DEFAULT (getdate()) FOR [NgayTao]
GO
ALTER TABLE [dbo].[DanhGiaGV]  WITH CHECK ADD FOREIGN KEY([MaGV_Nhan])
REFERENCES [dbo].[GiaoVien] ([MaGV])
GO
ALTER TABLE [dbo].[DanhGiaGV]  WITH CHECK ADD FOREIGN KEY([MaHS_Gui])
REFERENCES [dbo].[HOCSINH] ([MaHS])
GO
ALTER TABLE [dbo].[DIEM]  WITH CHECK ADD FOREIGN KEY([MaHS])
REFERENCES [dbo].[HOCSINH] ([MaHS])
GO
ALTER TABLE [dbo].[DIEM]  WITH CHECK ADD FOREIGN KEY([MaMon])
REFERENCES [dbo].[MONHOC] ([MaMon])
GO
ALTER TABLE [dbo].[GIAOVIEN_MONHOC]  WITH CHECK ADD FOREIGN KEY([MaMon])
REFERENCES [dbo].[MONHOC] ([MaMon])
GO
ALTER TABLE [dbo].[GIAOVIEN_MONHOC]  WITH CHECK ADD FOREIGN KEY([MaGV])
REFERENCES [dbo].[GiaoVien] ([MaGV])
GO
ALTER TABLE [dbo].[GVBM_NhanXet]  WITH CHECK ADD FOREIGN KEY([MaMon])
REFERENCES [dbo].[MONHOC] ([MaMon])
GO
ALTER TABLE [dbo].[GVBM_NhanXet]  WITH CHECK ADD FOREIGN KEY([MaGV])
REFERENCES [dbo].[GiaoVien] ([MaGV])
GO
ALTER TABLE [dbo].[GVBM_NhanXet]  WITH CHECK ADD FOREIGN KEY([MaHS])
REFERENCES [dbo].[HOCSINH] ([MaHS])
GO
ALTER TABLE [dbo].[HOCSINH]  WITH CHECK ADD FOREIGN KEY([Lop])
REFERENCES [dbo].[LOP] ([MaLop])
GO
ALTER TABLE [dbo].[KhieuNai]  WITH CHECK ADD FOREIGN KEY([MaGV_Nhan])
REFERENCES [dbo].[GiaoVien] ([MaGV])
GO
ALTER TABLE [dbo].[KhieuNai]  WITH CHECK ADD FOREIGN KEY([MaHS])
REFERENCES [dbo].[HOCSINH] ([MaHS])
GO
ALTER TABLE [dbo].[KHOANPHI]  WITH CHECK ADD FOREIGN KEY([MaHS])
REFERENCES [dbo].[HOCSINH] ([MaHS])
GO
ALTER TABLE [dbo].[LICHSU_SUA]  WITH CHECK ADD FOREIGN KEY([MaHS])
REFERENCES [dbo].[HOCSINH] ([MaHS])
GO
ALTER TABLE [dbo].[LOP]  WITH CHECK ADD FOREIGN KEY([GVCN])
REFERENCES [dbo].[GiaoVien] ([MaGV])
GO
ALTER TABLE [dbo].[THOIKHOABIEU]  WITH CHECK ADD FOREIGN KEY([MaLop])
REFERENCES [dbo].[LOP] ([MaLop])
GO
ALTER TABLE [dbo].[THOIKHOABIEU]  WITH CHECK ADD FOREIGN KEY([MaMon])
REFERENCES [dbo].[MONHOC] ([MaMon])
GO
ALTER TABLE [dbo].[THOIKHOABIEU]  WITH CHECK ADD FOREIGN KEY([MaGV])
REFERENCES [dbo].[GiaoVien] ([MaGV])
GO
ALTER TABLE [dbo].[ThongBaoHocSinh]  WITH CHECK ADD FOREIGN KEY([MaHS])
REFERENCES [dbo].[HOCSINH] ([MaHS])
GO
ALTER TABLE [dbo].[DIEM]  WITH CHECK ADD CHECK  (([HocKy]=(2) OR [HocKy]=(1)))
GO
ALTER TABLE [dbo].[GiaoVien]  WITH CHECK ADD  CONSTRAINT [chk_MaGV] CHECK  (([MaGV] like 'GV[0-9][0-9][0-9]'))
GO
ALTER TABLE [dbo].[GiaoVien] CHECK CONSTRAINT [chk_MaGV]
GO
ALTER TABLE [dbo].[GiaoVien]  WITH CHECK ADD  CONSTRAINT [chk_VaiTro] CHECK  (([VaiTro]='ADMIN' OR [VaiTro]='GVCN' OR [VaiTro]='GVBM'))
GO
ALTER TABLE [dbo].[GiaoVien] CHECK CONSTRAINT [chk_VaiTro]
GO
ALTER TABLE [dbo].[KHOANPHI]  WITH CHECK ADD CHECK  (([Muc_BHTN]=(4) OR [Muc_BHTN]=(3) OR [Muc_BHTN]=(2) OR [Muc_BHTN]=(1)))
GO
ALTER TABLE [dbo].[KHOANPHI]  WITH CHECK ADD CHECK  (([Thang_BHYT]=(12) OR [Thang_BHYT]=(6) OR [Thang_BHYT]=(3)))
GO
ALTER TABLE [dbo].[TAIKHOAN]  WITH CHECK ADD CHECK  (([VaiTro]='HOCSINH' AND [MaLienKet] like 'HS%' OR ([VaiTro]='ADMIN' OR [VaiTro]='GVCN' OR [VaiTro]='GVBM') AND [MaLienKet] like 'GV%'))
GO
ALTER TABLE [dbo].[TAIKHOAN]  WITH CHECK ADD CHECK  (([VaiTro]='ADMIN' OR [VaiTro]='GVCN' OR [VaiTro]='GVBM' OR [VaiTro]='HOCSINH'))
GO
ALTER TABLE [dbo].[THOIKHOABIEU]  WITH CHECK ADD CHECK  (([Buoi]=N'Chiều' OR [Buoi]=N'Sáng'))
GO
ALTER TABLE [dbo].[THOIKHOABIEU]  WITH CHECK ADD CHECK  (([Tiet]>=(1) AND [Tiet]<=(10)))
GO
ALTER TABLE [dbo].[THOIKHOABIEU]  WITH CHECK ADD CHECK  (([Thu]=N'Thứ 7' OR [Thu]=N'Thứ 6' OR [Thu]=N'Thứ 5' OR [Thu]=N'Thứ 4' OR [Thu]=N'Thứ 3' OR [Thu]=N'Thứ 2'))
GO
USE [master]
GO
ALTER DATABASE [QLHOCSINH_1_0] SET  READ_WRITE 
GO
