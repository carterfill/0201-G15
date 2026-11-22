-- Script tạo CSDL SweetBakery (dùng cho báo cáo / tạo database trống).
-- Ứng dụng cũng có thể tự tạo database bằng EF Code First (xem DbInitializer).
-- Tên bảng theo quy ước plural của Entity Framework; riêng MaGiamGia dùng [Table("MaGiamGia")].

CREATE DATABASE SweetBakery;
GO

USE SweetBakery;
GO

CREATE TABLE DanhMucs (
    MaDanhMuc INT IDENTITY(1,1) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500) NULL,
    HinhAnh NVARCHAR(255) NULL
);
GO

CREATE TABLE SanPhams (
    MaSanPham INT IDENTITY(1,1) PRIMARY KEY,
    TenSanPham NVARCHAR(150) NOT NULL,
    MoTa NVARCHAR(1000) NULL,
    MoTaChiTiet NVARCHAR(MAX) NULL,
    ThanhPhan NVARCHAR(MAX) NULL,
    BaoQuan NVARCHAR(500) NULL,
    KichThuoc NVARCHAR(255) NULL,
    Gia DECIMAL(18, 2) NOT NULL,
    GiaGoc DECIMAL(18, 2) NULL,
    HinhAnh NVARCHAR(255) NULL,
    Sao INT NOT NULL DEFAULT 5,
    DaBan INT NOT NULL DEFAULT 0,
    SoLuongTon INT NOT NULL DEFAULT 0,
    Hot BIT NOT NULL DEFAULT 0,
    MaDanhMuc INT NOT NULL,
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES DanhMucs(MaDanhMuc) ON DELETE CASCADE
);
GO

CREATE TABLE PhanLoaiSanPhams (
    MaPhanLoai INT IDENTITY(1,1) PRIMARY KEY,
    MaSanPham INT NOT NULL,
    TenPhanLoai NVARCHAR(100) NOT NULL,
    Gia DECIMAL(18, 2) NOT NULL,
    GiaGoc DECIMAL(18, 2) NULL,
    SoLuongTon INT NOT NULL DEFAULT 0,
    DaBan INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_PhanLoai_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPhams(MaSanPham) ON DELETE CASCADE
);
GO

CREATE TABLE NguoiDungs (
    MaNguoiDung INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(15) NULL,
    DiaChi NVARCHAR(255) NULL,
    VaiTro NVARCHAR(20) NOT NULL DEFAULT 'khach'
);
GO

CREATE TABLE DonHangs (
    MaDonHang INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung INT NOT NULL,
    NgayDat DATETIME NOT NULL,
    HoTenNguoiNhan NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(15) NULL,
    DiaChiGiao NVARCHAR(255) NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    MaVoucher NVARCHAR(100) NULL,
    PayOsOrderCode BIGINT NOT NULL DEFAULT 0,
    PaymentLinkId NVARCHAR(100) NULL,
    CheckoutUrl NVARCHAR(500) NULL,
    QrCode NVARCHAR(1000) NULL,
    PayOsReference NVARCHAR(100) NULL,
    ThoiGianThanhToan DATETIME NULL,
    PhuongThucThanhToan NVARCHAR(100) NULL,
    TrangThaiThanhToan NVARCHAR(100) NULL,
    TrangThai INT NOT NULL DEFAULT 1,
    PhiShip DECIMAL(18, 2) NOT NULL DEFAULT 0,
    GiamGia DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TongTien DECIMAL(18, 2) NOT NULL,
    CONSTRAINT FK_DonHang_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDungs(MaNguoiDung) ON DELETE CASCADE
);
GO

CREATE TABLE ChiTietDonHangs (
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaSanPham INT NOT NULL,
    MaPhanLoai INT NULL,
    TenSanPham NVARCHAR(150) NOT NULL,
    TenPhanLoai NVARCHAR(100) NULL,
    Gia DECIMAL(18, 2) NOT NULL,
    HinhAnh NVARCHAR(255) NULL,
    SoLuong INT NOT NULL,
    ThanhTien DECIMAL(18, 2) NOT NULL,
    CONSTRAINT FK_ChiTiet_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonHangs(MaDonHang) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTiet_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPhams(MaSanPham) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTiet_PhanLoai FOREIGN KEY (MaPhanLoai) REFERENCES PhanLoaiSanPhams(MaPhanLoai)
);
GO

CREATE TABLE MaGiamGia (
    MaGiamGiaId INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(50) NOT NULL UNIQUE,
    TieuDe NVARCHAR(200) NOT NULL,
    LoaiGiam NVARCHAR(20) NOT NULL,
    GiaTri DECIMAL(18, 2) NOT NULL,
    GiamToiDa DECIMAL(18, 2) NULL,
    DonToiThieu DECIMAL(18, 2) NOT NULL DEFAULT 0,
    SoLuong INT NOT NULL DEFAULT 0,
    NgayBatDau DATETIME NOT NULL,
    NgayKetThuc DATETIME NOT NULL,
    DangHoatDong BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE DanhGias (
    MaDanhGia INT IDENTITY(1,1) PRIMARY KEY,
    MaSanPham INT NOT NULL,
    MaNguoiDung INT NOT NULL,
    Sao INT NOT NULL,
    NoiDung NVARCHAR(1000) NOT NULL,
    NgayDanhGia DATETIME NOT NULL,
    DaDuyet BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_DanhGia_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPhams(MaSanPham) ON DELETE CASCADE,
    CONSTRAINT FK_DanhGia_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDungs(MaNguoiDung) ON DELETE CASCADE
);
GO

CREATE TABLE LienHes (
    MaLienHe INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    NoiDung NVARCHAR(1000) NULL,
    Loai NVARCHAR(20) NOT NULL,
    NgayGui DATETIME NOT NULL,
    DaXuLy BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE LichSuNhapKhoes (
    MaLichSu INT IDENTITY(1,1) PRIMARY KEY,
    MaPhanLoai INT NOT NULL,
    SoLuong INT NOT NULL,
    NgayNhap DATETIME NOT NULL,
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_LichSu_PhanLoai FOREIGN KEY (MaPhanLoai) REFERENCES PhanLoaiSanPhams(MaPhanLoai) ON DELETE CASCADE
);
GO

INSERT INTO DanhMucs (TenDanhMuc, MoTa, HinhAnh) VALUES
(N'Bánh Kem Sinh Nhật', N'Bánh kem tươi cao cấp cho ngày kỷ niệm ý nghĩa', 'banh-kem-dau-tay.jpg'),
(N'Bánh Mì & Pastry', N'Bánh mì sừng bò, bánh nướng chuẩn phong cách Pháp', 'croissant.jpg'),
(N'Bánh Mousse & Bánh Lạnh', N'Mát lạnh mềm mịn xua tan cái nóng ngày hè', 'mousse-xoai.jpg'),
(N'Macaron & Cookie', N'Bánh tráng miệng nhỏ xinh hương vị tinh tế', 'macaron.jpg');
GO

INSERT INTO SanPhams (TenSanPham, MoTa, MoTaChiTiet, ThanhPhan, BaoQuan, KichThuoc, Gia, GiaGoc, HinhAnh, Sao, DaBan, SoLuongTon, Hot, MaDanhMuc) VALUES
(N'Bánh Kem Dâu Tây Đà Lạt', N'Bánh kem tươi mềm xốp phủ ngập dâu tây Đà Lạt tươi mọng ngọt dịu.', N'Bánh kem dâu tây là món bán chạy nhất tại Sweet Bakery. Cốt bánh chiffon vani mềm xốp kết hợp hoàn hảo cùng kem tươi whipping béo nhẹ từ New Zealand, ít ngọt không ngấy. Bề mặt bánh được trang trí bằng những trái dâu tây Đà Lạt tuyển chọn kỹ lưỡng, mọng nước và thơm nồng.', N'Cốt bông lan Chiffon vani, kem sữa tươi New Zealand, dâu tây tươi Đà Lạt, mứt dâu handmade, lá hương thảo trang trí.', N'Bảo quản ở nhiệt độ 2 - 6°C trong tủ mát. Dùng ngon nhất trong vòng 24 - 48 giờ sau khi nhận bánh.', N'Có nhiều kích cỡ: 16cm, 20cm, 24cm | Tặng kèm nến, muỗng, dao cắt bánh', 250000, 290000, 'banh-kem-dau-tay.jpg', 5, 218, 28, 1, 1),
(N'Bánh Mì Sừng Bò (Croissant Bơ Pháp)', N'Bánh ngàn lớp giòn rụm bên ngoài, thơm lừng bơ Pháp cao cấp bên trong.', N'Croissant truyền thống chuẩn kỹ thuật cán bột thủ công nhiều lớp. Khi nướng chín, bánh nở bung phồng xốp giòn rụm, từng thớ bánh thơm lừng mùi bơ Elle & Vire nhập khẩu từ Pháp. Thích hợp dùng kèm cà phê hoặc trà nóng cho bữa sáng tràn đầy năng lượng.', N'Bột mì thượng hạng, bơ lạt nguyên chất Elle & Vire Pháp, men tươi nở chậm, sữa tươi không đường, muối biển.', N'Bảo quản nơi khô ráo, thoáng mát trong 2 ngày. Có thể hâm nóng lại bằng nồi chiên không dầu 160°C trong 3 phút để vỏ giòn lại.', N'Trọng lượng 85g / chiếc | Nướng mới 2 mẻ mỗi ngày: 7h00 và 14h00', 35000, 45000, 'croissant.jpg', 5, 540, 40, 1, 2),
(N'Bánh Macaron Cầu Vồng Pháp', N'Hộp 6 bánh macaron giòn ngọt đủ màu sắc và các vị trái cây tự nhiên.', N'Hộp quà tặng Macaron 6 chiếc gồm 6 hương vị tinh tế: Dâu tây, Matcha Nhật Bản, Chocolate đen, Chanh dây, Việt quất và Vani Madagascar. Vỏ bánh giòn xốp bên ngoài, dẻo dai bên trong cùng lớp nhân ganache sánh mịn tan ngay trên đầu lưỡi.', N'Bột hạnh nhân xay mịn, đường bột cao cấp, lòng trắng trứng tiệt trùng, bơ hạt dẻ, sô cô la Callebaut, chiết xuất trái cây tự nhiên.', N'Bảo quản ngăn mát tủ lạnh dùng trong 5 ngày. Đem ra nhiệt độ phòng khoảng 10 phút trước khi thưởng thức.', N'Hộp 6 chiếc có nơ thắt sang trọng thích hợp làm quà tặng', 120000, 150000, 'macaron.jpg', 5, 185, 0, 0, 4),
(N'Bánh Mousse Xoài Nhiệt Đới', N'Bánh mousse mát lạnh vị chua ngọt thanh mát từ xoài cát Hòa Lộc.', N'Chiếc bánh mousse thanh mát là lựa chọn tuyệt vời cho những ai yêu thích vị chua ngọt tự nhiên của trái cây nhiệt đới. Lớp mousse vàng ươm núng nính làm từ sốt xoài cát tươi nguyên chất, bên dưới là đế bánh bông lan mềm mịn và lớp thạch gương xoài bóng bẩy bên trên.', N'Thịt xoài cát tươi, gelatin lá Đức, kem whipping tươi, sữa chua không đường, đế bông lan vani, đường mía.', N'Bảo quản liên tục trong ngăn mát tủ lạnh từ 1 - 4°C. Dùng ngon nhất trong vòng 2 ngày.', N'Cúp bánh tam giác trọng lượng 120g', 55000, 65000, 'mousse-xoai.jpg', 4, 312, 25, 1, 3),
(N'Bánh Kem Chocolate Truffle', N'Vị chocolate đen 70% Bỉ đậm đà, sang trọng cho các bữa tiệc sinh nhật.', N'Bánh Kem Chocolate Truffle là tuyệt tác dành riêng cho các tín đồ mê sô-cô-la đích thực. Lớp ganache bóng loáng phủ bên ngoài lớp kem mousse chocolate đen 70% từ vương quốc Bỉ, xen kẽ với các tầng cốt bánh ẩm mượt đậm đà, đắng nhẹ hậu vị ngọt ngào.', N'Chocolate đen nguyên chất 70% Bỉ, bột ca cao nguyên chất, kem whipping béo, cốt bánh bông lan chocolate ẩm, rượu rum nhẹ.', N'Bảo quản ở nhiệt độ mát 2 - 6°C. Tránh để nơi có ánh nắng trực tiếp hoặc nhiệt độ cao.', N'Có size 18cm và 22cm | Tặng kèm trọn bộ nến hoa sen và phụ kiện tiệc', 280000, 320000, 'banh-chocolate.jpg', 5, 198, 16, 1, 1),
(N'Bánh Tiramisu Ý Cổ Điển', N'Hương vị cà phê nồng nàn hòa quyện phô mai Mascarpone béo ngậy thơm ngon.', N'Tiramisu chuẩn vị nước Ý được làm từ phô mai Mascarpone nhập khẩu kết hợp cùng từng chiếc bánh sâm-panh (Ladyfinger) thấm đẫm cà phê espresso đậm đà và chút rượu Marsala thơm nồng. Phía trên rắc một lớp bột cacao đắng tạo nên sự cân bằng hương vị hoàn hảo.', N'Phô mai Mascarpone Ý, bánh Ladyfinger, cà phê Espresso thượng hạng, rượu hương nồng nhẹ, trứng gà tiệt trùng, bột cacao nguyên chất.', N'Bảo quản trong ngăn mát 2 - 5°C. Thưởng thức lạnh để cảm nhận rõ từng tầng hương vị béo ngậy.', N'Hộp thiếc vintage hoặc hộp mica 150g', 65000, 75000, 'tiramisu.jpg', 5, 420, 30, 1, 3),
(N'Bánh Mì Sừng Bò Hạnh Nhân', N'Croissant phủ sốt kem hạnh nhân béo ngậy và hạt hạnh nhân thái lát giòn rụm.', N'Phiên bản nâng cấp đặc biệt của Croissant bơ truyền thống: bánh được quét đẫm một lớp kem hạnh nhân ngọt bùi (Frangipane) từ trong ra ngoài, sau đó rắc ngập tràn hạnh nhân lát nướng thơm vàng giòn rụm.', N'Bột mì Pháp, bơ lạt nguyên chất, bột hạnh nhân, hạnh nhân lát sấy giòn, đường bột trang trí.', N'Bảo quản ở nhiệt độ phòng trong 24 giờ hoặc ngăn mát tủ lạnh 3 ngày.', N'Trọng lượng 110g / chiếc', 45000, 55000, 'croissant.jpg', 5, 176, 20, 0, 2),
(N'Bánh Kem Dâu Phô Mai Tươi', N'Sự kết hợp quyến rũ giữa kem phô mai béo ngậy và mứt dâu tây chua thanh.', N'Dành cho những bạn thích vị phô mai đậm đà nhưng không hề bị ngấy. Cốt bánh vani xen lẫn lớp phô mai kem mịn màng và dâu tươi cắt hạt lựu, mang đến cảm giác tan chảy ngay khi thưởng thức miếng đầu tiên.', N'Cream cheese cao cấp, kem tươi động vật, dâu tây tươi, sốt dâu nấu thủ công, cốt bông lan mềm mịn.', N'Bảo quản tủ lạnh từ 2 - 5°C. Hạn sử dụng trong 48 giờ.', N'Có size 16cm và 20cm', 260000, 300000, 'banh-kem-dau-tay.jpg', 5, 145, 12, 0, 1);
GO

INSERT INTO PhanLoaiSanPhams (MaSanPham, TenPhanLoai, Gia, GiaGoc, SoLuongTon, DaBan) VALUES
(1, N'16cm (4 - 6 người)', 250000, 290000, 15, 150),
(1, N'20cm (6 - 8 người)', 350000, 390000, 8, 50),
(1, N'24cm (8 - 12 người)', 450000, 490000, 5, 18),
(2, N'Mặc định', 35000, 45000, 40, 540),
(3, N'Hộp 6 chiếc', 120000, 150000, 0, 185),
(4, N'Cúp 120g', 55000, 65000, 25, 312),
(5, N'18cm (6 - 8 người)', 280000, 320000, 10, 160),
(5, N'22cm (8 - 12 người)', 380000, 420000, 6, 38),
(6, N'Hộp 150g', 65000, 75000, 30, 420),
(7, N'Mặc định', 45000, 55000, 20, 176),
(8, N'16cm (4 - 6 người)', 260000, 300000, 8, 115),
(8, N'20cm (6 - 8 người)', 360000, 400000, 4, 30);
GO

INSERT INTO NguoiDungs (HoTen, Email, MatKhau, SoDienThoai, DiaChi, VaiTro) VALUES
(N'Quản Trị Viên', 'admin@sweetbakery.vn', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', '0912345678', N'123 Đường Tân Sơn, An Hội Tây, TP. Hồ Chí Minh', 'admin'),
(N'Lê Hương Mai', 'huongmai@gmail.com', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', '0918123456', N'Số 12 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh', 'khach');
GO

INSERT INTO DonHangs (MaNguoiDung, NgayDat, HoTenNguoiNhan, SoDienThoai, DiaChiGiao, GhiChu, MaVoucher, PhuongThucThanhToan, TrangThaiThanhToan, TrangThai, PhiShip, GiamGia, TongTien) VALUES
(2, '2026-10-10 14:30:00', N'Trần Mai Anh', '0918123456', N'Số 45 Lê Duẩn, Bến Nghé, Quận 1, TP. Hồ Chí Minh', N'Vui lòng vẽ chữ ''Chúc mừng sinh nhật Mẹ'' lên bánh kem giúp mình nhé!', 'SWEET20', N'Chuyển khoản QR Ngân hàng', N'Đã thanh toán', 4, 25000, 20000, 320000),
(2, '2026-10-12 09:15:00', N'Nguyễn Văn Tuấn', '0909876543', N'120 Điện Biên Phủ, Phường 15, Quận Bình Thạnh, TP. Hồ Chí Minh', N'Giao trước 11h trưa để kịp liên hoan văn phòng', NULL, N'Tiền mặt khi nhận bánh (COD)', N'Chưa thanh toán', 2, 15000, 0, 205000);
GO

INSERT INTO ChiTietDonHangs (MaDonHang, MaSanPham, MaPhanLoai, TenSanPham, TenPhanLoai, Gia, HinhAnh, SoLuong, ThanhTien) VALUES
(1, 1, 1, N'Bánh Kem Dâu Tây Đà Lạt', N'16cm (4 - 6 người)', 250000, 'banh-kem-dau-tay.jpg', 1, 250000),
(1, 6, 9, N'Bánh Tiramisu Ý Cổ Điển', N'Hộp 150g', 65000, 'tiramisu.jpg', 1, 65000),
(2, 2, 4, N'Bánh Mì Sừng Bò (Croissant Bơ Pháp)', N'Mặc định', 35000, 'croissant.jpg', 2, 70000),
(2, 3, 5, N'Bánh Macaron Cầu Vồng Pháp', N'Hộp 6 chiếc', 120000, 'macaron.jpg', 1, 120000);
GO

INSERT INTO MaGiamGia (Code, TieuDe, LoaiGiam, GiaTri, GiamToiDa, DonToiThieu, SoLuong, NgayBatDau, NgayKetThuc, DangHoatDong) VALUES
('SWEET20', N'Giảm 20.000 đ cho đơn từ 100.000 đ', 'so-tien', 20000, NULL, 100000, 99, '2026-01-01', '2026-12-31 23:59:59', 1),
('FREESHIP', N'Ưu đãi 20.000 đ cho đơn từ 150.000 đ', 'so-tien', 20000, NULL, 150000, 80, '2026-01-01', '2026-12-31 23:59:59', 1),
('SINHNHAT', N'Sinh nhật vui vẻ - giảm 10% tối đa 50.000 đ', 'phan-tram', 10, 50000, 200000, 50, '2026-01-01', '2026-12-31 23:59:59', 1);
GO

INSERT INTO DanhGias (MaSanPham, MaNguoiDung, Sao, NoiDung, NgayDanhGia, DaDuyet) VALUES
(1, 2, 5, N'Bánh tươi, kem nhẹ không ngấy, giao đúng giờ. Cả nhà mình rất thích!', '2026-10-11 09:00:00', 1),
(2, 2, 5, N'Croissant giòn thơm bơ, ăn kèm cà phê rất hợp.', '2026-10-13 10:30:00', 1),
(6, 2, 4, N'Vị cà phê đậm, hơi ngọt với mình nhưng nhìn chung ngon.', '2026-10-15 15:00:00', 0);
GO

INSERT INTO LienHes (HoTen, Email, NoiDung, Loai, NgayGui, DaXuLy) VALUES
(N'Nguyễn Thu Hà', 'thuha@gmail.com', N'Mình muốn đặt một bánh kem 20cm có chữ Happy Birthday, giao chiều thứ 7.', 'lien-he', '2026-10-16 08:00:00', 0),
(N'Khách nhận tin', 'nhantin@gmail.com', N'Đăng ký nhận tin khuyến mãi', 'nhap-tin', '2026-10-17 09:30:00', 1);
GO

INSERT INTO LichSuNhapKhoes (MaPhanLoai, SoLuong, NgayNhap, GhiChu) VALUES
(1, 10, '2026-10-09 07:00:00', N'Nhập bánh dâu tây đầu tuần'),
(4, 20, '2026-10-09 07:30:00', N'Nhập croissant cho bữa sáng');
GO