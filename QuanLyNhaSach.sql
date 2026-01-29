-- Tạo database cho phần mềm quản lý nhà sách C#
CREATE DATABASE QuanLyNhaSach;
GO

USE QuanLyNhaSach;
GO

-- Bảng Nhà xuất bản
CREATE TABLE NhaXuatBan (
    MaNXB INT PRIMARY KEY IDENTITY(1,1),
    TenNXB NVARCHAR(255) NOT NULL,
    DiaChi NVARCHAR(500),
    DienThoai VARCHAR(15),
    Email VARCHAR(100)
);

-- Bảng Thể loại
CREATE TABLE TheLoai (
    MaLoai INT PRIMARY KEY IDENTITY(1,1),
    TenLoai NVARCHAR(100) NOT NULL
);

-- Bảng Nhà cung cấp
CREATE TABLE NhaCungCap (
    MaNCC INT PRIMARY KEY IDENTITY(1,1),
    TenNCC NVARCHAR(255) NOT NULL,
    DiaChi NVARCHAR(500),
    DienThoai VARCHAR(15),
    Email VARCHAR(100)
);

-- Bảng Nhân viên
CREATE TABLE NhanVien (
    MaNV INT PRIMARY KEY IDENTITY(1,1),
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    DienThoai VARCHAR(15),
    Luong DECIMAL(12,2),
    Anh NVARCHAR(255)
);

-- Bảng Khách hàng
CREATE TABLE KhachHang (
    MaKH INT PRIMARY KEY IDENTITY(1,1),
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    DienThoai VARCHAR(15),
    DiaChi NVARCHAR(500)
);

-- Bảng Sách
CREATE TABLE Sach (
    MaSach INT PRIMARY KEY IDENTITY(1,1),
    TenSach NVARCHAR(255) NOT NULL,
    MaLoai INT NOT NULL,
    MaNXB INT NOT NULL,
    TacGia NVARCHAR(100),
    DonGia DECIMAL(10,2) NOT NULL,
    SoLuongTon INT DEFAULT 0,
    Anh NVARCHAR(255),
    FOREIGN KEY (MaLoai) REFERENCES TheLoai(MaLoai),
    FOREIGN KEY (MaNXB) REFERENCES NhaXuatBan(MaNXB)
);

-- Bảng Hóa đơn
CREATE TABLE HoaDon (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    MaKH INT,
    MaNV INT NOT NULL,
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(12,2) DEFAULT 0,
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- Bảng Chi tiết hóa đơn
CREATE TABLE ChiTietHoaDon (
    MaCTHD INT PRIMARY KEY IDENTITY(1,1),
    MaHD INT NOT NULL,
    MaSach INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);

-- Bảng Phiếu nhập
CREATE TABLE PhieuNhap (
    MaPN INT PRIMARY KEY IDENTITY(1,1),
    MaNCC INT NOT NULL,
    MaNV INT NOT NULL,
    NgayNhap DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(12,2) DEFAULT 0,
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- Bảng Chi tiết phiếu nhập
CREATE TABLE ChiTietPhieuNhap (
    MaCTPN INT PRIMARY KEY IDENTITY(1,1),
    MaPN INT NOT NULL,
    MaSach INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGiaNhap DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN),
    FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);

-- Bảng Tài khoản
CREATE TABLE TaiKhoan (
    MaTK INT PRIMARY KEY IDENTITY(1,1),
    MaNV INT NOT NULL,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(255) NOT NULL,
    QuanTriVien BIT,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);


-- Chèn dữ liệu vào bảng NhaCungCap
INSERT INTO NhaCungCap (TenNCC, DienThoai, DiaChi) VALUES
(N'Fahasa', '0828579141', N'Thành Phố Hồ Chí Minh'),
(N'Phương Nam', '0828679141', N'Thành Phố Hồ Chí Minh'),
(N'Nhã Nam', '0828779141', N'Thành Phố Hồ Chí Minh'),
(N'Đinh Tị Books', '0828879141', N'Thành Phố Hồ Chí Minh');

-- Chèn dữ liệu vào bảng KhachHang
INSERT INTO KhachHang (HoTen, DienThoai, Email, DiaChi) VALUES
(N'Huỳnh Ngọc Tiền', '0828479142', 'hnt@gmail.com', N'Hòa Thành, Tây Ninh'),
(N'Võ Hoàng Tiến', '0828479143', 'vht@gmail.com', N'Tân Phú, Thành Phố Hồ Chí Minh'),
(N'Chung Vĩ Tín', '0828479144', 'cvt@gmail.com', N'Quận 1, Thành Phố Hồ Chí Minh'),
(N'Võ Nguyễn Xuân Trường', '0828479145', 'vnxt@gmail.com', N'Quận 6, Thành Phố Hồ Chí Minh'),
(N'Lê Đông Triều', '0828479145', 'ldt@gmail.com', N'Thành phố Huế');

-- Chèn dữ liệu vào bảng NhanVien
INSERT INTO NhanVien (HoTen, DienThoai, Luong, Anh) VALUES
(N'Tien', '0828479141', 10000000, 'tien.png'),
(N'Khoa', '0828479151', 0, 'tien.png');


-- Chèn dữ liệu vào bảng TaiKhoan
INSERT INTO TaiKhoan (MaNV, TenDangNhap, MatKhau, QuanTriVien) VALUES
(1, 'admin', '$2a$11$rBAsoAclQJF7URLk4wx5tO8jiNHBHkq1CwIHCxoaVuJxqUhTZnMWe', 1), --mat khau : admin123
(2, 'nhanvien1', '$2a$11$QnJUtOQQFjAjUokERtMScuRINGtmU49vwU4/d1NFKxBPfpLGK.RzW', 0); --mat khau : nv1123

-- Chèn dữ liệu vào bảng TheLoai
INSERT INTO TheLoai (TenLoai) VALUES
(N'Lịch sử - Chính trị'),
(N'Kinh tế'),
(N'Văn hóa xã hội'),
(N'Thiếu nhi'),
(N'Ngoại ngữ - Từ điển'),
(N'Văn học'),
(N'Sức khỏe & Cuộc sống');

-- Chèn dữ liệu vào bảng NhaXuatBan
INSERT INTO NhaXuatBan (TenNXB, DiaChi, DienThoai) VALUES
(N'Nhà xuất bản tổng hợp thành phố Hồ Chí Minh', N'Thành phố Hồ Chí Minh', '02838238191'),
(N'Nhà Xuất bản Kim Đồng', N'Thành phố Hồ Chí Minh', '02838238192'),
(N'Nhà Xuất bản Giáo dục', N'Thành phố Hồ Chí Minh', '02838238193'),
(N'Nhà Xuất bản Văn học', N'Thành phố Hồ Chí Minh', '02838238194');

-- Chèn dữ liệu vào bảng Sach
INSERT INTO Sach (TenSach, MaLoai, MaNXB, TacGia, DonGia, SoLuongTon, Anh) VALUES
(N'Lịch sử Việt Nam qua chính sử Trung Hoa', 1, 1, N'Cao Tự Thanh', 102000, 50, N'LichSuVietNamQuaChinhSuTrungHoa.jpg'),
(N'Quân dân Nam Kỳ kháng Pháp trên mặt trận quân sự và văn chương (1859 - 1885)', 1, 1, N'Nguyễn Duy Oanh', 49000, 50, N'QuandanNamKyKhangPhap.jpg'),
(N'30 năm chiến tranh cách mạng Việt Nam (1945 - 1975) - Hỏi và Đáp', 1, 1, N'Nguyễn Huy Toàn', 59000, 50, N'30NamChienTranhCachMangVietNam.jpg'),
(N'Kinh tế học trong tầm tay - Hành trang cho tương lai', 2, 1, N'Lê Khánh', 43000, 50, N'KinhTeHocTrongTamTay.jpg'),
(N'ChatGPT - Bí quyết thành công cho cán bộ nhà nước trong thời đại số', 2, 1, N'Đinh Trung Hiếu', 65000, 50, N'ChatGPTBiQuyetThanhCong.jpg'),
(N'"Câu view" & Kinh tế chú ý', 2, 1, N'Đỗ Đình Tấn', 54000, 50, N'CauViewKinhTeChuY.jpg'),
(N'Kỳ lân công nghệ: Giấc mơ, hiện thực và sự tan biến...', 2, 1, N'Thẩm Hồng Thụy', 54000, 50, N'KyLanCongNghe.jpg'),
(N'Việt Nam sử luận - Góc nhìn đa chiều', 3, 1, N'Trịnh Vĩnh Thường', 83000, 50, N'VietNamSuLuan.jpg'),
(N'Sài Gòn - Thành phố Hồ Chí Minh đổi thay qua những khung hình (1975 - 2025)', 3, 1, N'Tam Thái', 148000, 50, N'SaiGonThanhPhoHoChiMinhDoiThay.jpg'),
(N'Bàn Về Đạo Nho', 3, 1, N'Nguyễn Khắc Viện', 47000, 50, N'BanVeDaoNho.jpg'),
(N'Ngõ nhà Na', 4, 2, N'Bùi Sao', 19000, 50, N'NgoNhaNa.jpg'),
(N'Kho báu của nhà Tom', 4, 2, N'Bùi Sao', 19000, 50, N'KhoBauCuaNhaTom.jpg'),
(N'Cả làng biết bay', 4, 2, N'Thu Trân', 26000, 50, N'CaLangBietBay.jpg'),
(N'Từ điển Việt - Hàn', 5, 3, N'Lê Huy Khoa', 147000, 50, N'TuDienVietHan.jpg'),
(N'Hoàn thiện kỹ năng dựng câu Tiếng Anh - Refining English sentence building', 5, 3, N'Lê Minh Diệu', 63000, 50, N'HoanThienKyNangDungCauTiengAnh.jpg'),
(N'Thực hành biên dịch hiệu quả', 5, 3, N'Nguyễn Mạnh Thảo', 25000, 50, N'ThucHanhBienDichHieuQua.jpg'),
(N'Cuộc tiến hóa Văn học Việt Nam', 6, 4, N'Kiều Thanh Quế', 52000, 50, N'CuocTienHoaVanHocVietNam.jpg'),
(N'Người thợ mộc và tấm ván thiên', 6, 4, N'Ma Văn Kháng', 58000, 50, N'NguoiThoMocVaTamVanThien.jpg'),
(N'Phố Hàn', 6, 4, N'Thạch Quang Huy', 43000, 50, N'PhoHan.jpg'),
(N'Đôi bạn', 6, 4, N'Nhất Linh', 50000, 50, N'DoiBan.jpg'),
(N'Dừng lại để ... nghĩ', 6, 4, N'Đinh Thùy Hương', 34000, 50, N'DungLaiDeNghi.jpg'),
(N'Xoa bóp', 7, 1, N'Nguyễn Mạnh Trí', 25000, 50, N'XoaBop.jpg'),
(N'Bệnh tim mạch ở người lớn', 7, 1, N'BS. Ngô Bảo Khoa', 32000, 50, N'BenhTimMachONguoiLon.jpg');