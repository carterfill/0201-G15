using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace SweetBakery.Models
{
    public class DbInitializer : DropCreateDatabaseIfModelChanges<ShopDbContext>
    {
        private void ThemPhanLoai(SanPham sanPham, string ten, decimal gia, decimal? giaGoc, int soLuongTon, int daBan)
        {
            sanPham.PhanLoais.Add(new PhanLoaiSanPham
            {
                TenPhanLoai = ten,
                Gia = gia,
                GiaGoc = giaGoc,
                SoLuongTon = soLuongTon,
                DaBan = daBan
            });
        }

        protected override void Seed(ShopDbContext db)
        {
            var admin = new NguoiDung
            {
                HoTen = "Quản Trị Viên",
                Email = "admin@sweetbakery.vn",
                MatKhau = BaoMat.BamMatKhau("admin123"),
                SoDienThoai = "0912345678",
                DiaChi = "123 Đường Tân Sơn, An Hội Tây, TP. Hồ Chí Minh",
                VaiTro = "admin"
            };
            var khach = new NguoiDung
            {
                HoTen = "Lê Hương Mai",
                Email = "huongmai@gmail.com",
                MatKhau = BaoMat.BamMatKhau("123456"),
                SoDienThoai = "0918123456",
                DiaChi = "Số 12 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh",
                VaiTro = "khach"
            };
            db.NguoiDungs.Add(admin);
            db.NguoiDungs.Add(khach);

            var dmKem = new DanhMuc
            {
                TenDanhMuc = "Bánh Kem Sinh Nhật",
                MoTa = "Bánh kem tươi cao cấp cho ngày kỷ niệm ý nghĩa",
                HinhAnh = "banh-kem-dau-tay.jpg"
            };
            var dmPastry = new DanhMuc
            {
                TenDanhMuc = "Bánh Mì & Pastry",
                MoTa = "Bánh mì sừng bò, bánh nướng chuẩn phong cách Pháp",
                HinhAnh = "croissant.jpg"
            };
            var dmMousse = new DanhMuc
            {
                TenDanhMuc = "Bánh Mousse & Bánh Lạnh",
                MoTa = "Mát lạnh mềm mịn xua tan cái nóng ngày hè",
                HinhAnh = "mousse-xoai.jpg"
            };
            var dmMacaron = new DanhMuc
            {
                TenDanhMuc = "Macaron & Cookie",
                MoTa = "Bánh tráng miệng nhỏ xinh hương vị tinh tế",
                HinhAnh = "macaron.jpg"
            };
            db.DanhMucs.Add(dmKem);
            db.DanhMucs.Add(dmPastry);
            db.DanhMucs.Add(dmMousse);
            db.DanhMucs.Add(dmMacaron);

            var sp1 = new SanPham
            {
                TenSanPham = "Bánh Kem Dâu Tây Đà Lạt",
                Gia = 250000,
                GiaGoc = 290000,
                HinhAnh = "banh-kem-dau-tay.jpg",
                MoTa = "Bánh kem tươi mềm xốp phủ ngập dâu tây Đà Lạt tươi mọng ngọt dịu.",
                MoTaChiTiet = "Bánh kem dâu tây là món bán chạy nhất tại Sweet Bakery. Cốt bánh chiffon vani mềm xốp kết hợp hoàn hảo cùng kem tươi whipping béo nhẹ từ New Zealand, ít ngọt không ngấy. Bề mặt bánh được trang trí bằng những trái dâu tây Đà Lạt tuyển chọn kỹ lưỡng, mọng nước và thơm nồng.",
                ThanhPhan = "Cốt bông lan Chiffon vani, kem sữa tươi New Zealand, dâu tây tươi Đà Lạt, mứt dâu handmade, lá hương thảo trang trí.",
                BaoQuan = "Bảo quản ở nhiệt độ 2 - 6°C trong tủ mát. Dùng ngon nhất trong vòng 24 - 48 giờ sau khi nhận bánh.",
                KichThuoc = "Có nhiều kích cỡ: 16cm, 20cm, 24cm | Tặng kèm nến, muỗng, dao cắt bánh",
                Sao = 5,
                DaBan = 218,
                SoLuongTon = 15,
                Hot = true,
                DanhMuc = dmKem
            };
            var sp2 = new SanPham
            {
                TenSanPham = "Bánh Mì Sừng Bò (Croissant Bơ Pháp)",
                Gia = 35000,
                GiaGoc = 45000,
                HinhAnh = "croissant.jpg",
                MoTa = "Bánh ngàn lớp giòn rụm bên ngoài, thơm lừng bơ Pháp cao cấp bên trong.",
                MoTaChiTiet = "Croissant truyền thống chuẩn kỹ thuật cán bột thủ công nhiều lớp. Khi nướng chín, bánh nở bung phồng xốp giòn rụm, từng thớ bánh thơm lừng mùi bơ Elle & Vire nhập khẩu từ Pháp. Thích hợp dùng kèm cà phê hoặc trà nóng cho bữa sáng tràn đầy năng lượng.",
                ThanhPhan = "Bột mì thượng hạng, bơ lạt nguyên chất Elle & Vire Pháp, men tươi nở chậm, sữa tươi không đường, muối biển.",
                BaoQuan = "Bảo quản nơi khô ráo, thoáng mát trong 2 ngày. Có thể hâm nóng lại bằng nồi chiên không dầu 160°C trong 3 phút để vỏ giòn lại.",
                KichThuoc = "Trọng lượng 85g / chiếc | Nướng mới 2 mẻ mỗi ngày: 7h00 và 14h00",
                Sao = 5,
                DaBan = 540,
                SoLuongTon = 40,
                Hot = true,
                DanhMuc = dmPastry
            };
            var sp3 = new SanPham
            {
                TenSanPham = "Bánh Macaron Cầu Vồng Pháp",
                Gia = 120000,
                GiaGoc = 150000,
                HinhAnh = "macaron.jpg",
                MoTa = "Hộp 6 bánh macaron giòn ngọt đủ màu sắc và các vị trái cây tự nhiên.",
                MoTaChiTiet = "Hộp quà tặng Macaron 6 chiếc gồm 6 hương vị tinh tế: Dâu tây, Matcha Nhật Bản, Chocolate đen, Chanh dây, Việt quất và Vani Madagascar. Vỏ bánh giòn xốp bên ngoài, dẻo dai bên trong cùng lớp nhân ganache sánh mịn tan ngay trên đầu lưỡi.",
                ThanhPhan = "Bột hạnh nhân xay mịn, đường bột cao cấp, lòng trắng trứng tiệt trùng, bơ hạt dẻ, sô cô la Callebaut, chiết xuất trái cây tự nhiên.",
                BaoQuan = "Bảo quản ngăn mát tủ lạnh dùng trong 5 ngày. Đem ra nhiệt độ phòng khoảng 10 phút trước khi thưởng thức.",
                KichThuoc = "Hộp 6 chiếc có nơ thắt sang trọng thích hợp làm quà tặng",
                Sao = 5,
                DaBan = 185,
                SoLuongTon = 0,
                Hot = false,
                DanhMuc = dmMacaron
            };
            var sp4 = new SanPham
            {
                TenSanPham = "Bánh Mousse Xoài Nhiệt Đới",
                Gia = 55000,
                GiaGoc = 65000,
                HinhAnh = "mousse-xoai.jpg",
                MoTa = "Bánh mousse mát lạnh vị chua ngọt thanh mát từ xoài cát Hòa Lộc.",
                MoTaChiTiet = "Chiếc bánh mousse thanh mát là lựa chọn tuyệt vời cho những ai yêu thích vị chua ngọt tự nhiên của trái cây nhiệt đới. Lớp mousse vàng ươm núng nính làm từ sốt xoài cát tươi nguyên chất, bên dưới là đế bánh bông lan mềm mịn và lớp thạch gương xoài bóng bẩy bên trên.",
                ThanhPhan = "Thịt xoài cát tươi, gelatin lá Đức, kem whipping tươi, sữa chua không đường, đế bông lan vani, đường mía.",
                BaoQuan = "Bảo quản liên tục trong ngăn mát tủ lạnh từ 1 - 4°C. Dùng ngon nhất trong vòng 2 ngày.",
                KichThuoc = "Cúp bánh tam giác trọng lượng 120g",
                Sao = 4,
                DaBan = 312,
                SoLuongTon = 25,
                Hot = true,
                DanhMuc = dmMousse
            };
            var sp5 = new SanPham
            {
                TenSanPham = "Bánh Kem Chocolate Truffle",
                Gia = 280000,
                GiaGoc = 320000,
                HinhAnh = "banh-chocolate.jpg",
                MoTa = "Vị chocolate đen 70% Bỉ đậm đà, sang trọng cho các bữa tiệc sinh nhật.",
                MoTaChiTiet = "Bánh Kem Chocolate Truffle là tuyệt tác dành riêng cho các tín đồ mê sô-cô-la đích thực. Lớp ganache bóng loáng phủ bên ngoài lớp kem mousse chocolate đen 70% từ vương quốc Bỉ, xen kẽ với các tầng cốt bánh ẩm mượt đậm đà, đắng nhẹ hậu vị ngọt ngào.",
                ThanhPhan = "Chocolate đen nguyên chất 70% Bỉ, bột ca cao nguyên chất, kem whipping béo, cốt bánh bông lan chocolate ẩm, rượu rum nhẹ.",
                BaoQuan = "Bảo quản ở nhiệt độ mát 2 - 6°C. Tránh để nơi có ánh nắng trực tiếp hoặc nhiệt độ cao.",
                KichThuoc = "Có size 18cm và 22cm | Tặng kèm trọn bộ nến hoa sen và phụ kiện tiệc",
                Sao = 5,
                DaBan = 198,
                SoLuongTon = 10,
                Hot = true,
                DanhMuc = dmKem
            };
            var sp6 = new SanPham
            {
                TenSanPham = "Bánh Tiramisu Ý Cổ Điển",
                Gia = 65000,
                GiaGoc = 75000,
                HinhAnh = "tiramisu.jpg",
                MoTa = "Hương vị cà phê nồng nàn hòa quyện phô mai Mascarpone béo ngậy thơm ngon.",
                MoTaChiTiet = "Tiramisu chuẩn vị nước Ý được làm từ phô mai Mascarpone nhập khẩu kết hợp cùng từng chiếc bánh sâm-panh (Ladyfinger) thấm đẫm cà phê espresso đậm đà và chút rượu Marsala thơm nồng. Phía trên rắc một lớp bột cacao đắng tạo nên sự cân bằng hương vị hoàn hảo.",
                ThanhPhan = "Phô mai Mascarpone Ý, bánh Ladyfinger, cà phê Espresso thượng hạng, rượu hương nồng nhẹ, trứng gà tiệt trùng, bột cacao nguyên chất.",
                BaoQuan = "Bảo quản trong ngăn mát 2 - 5°C. Thưởng thức lạnh để cảm nhận rõ từng tầng hương vị béo ngậy.",
                KichThuoc = "Hộp thiếc vintage hoặc hộp mica 150g",
                Sao = 5,
                DaBan = 420,
                SoLuongTon = 30,
                Hot = true,
                DanhMuc = dmMousse
            };
            var sp7 = new SanPham
            {
                TenSanPham = "Bánh Mì Sừng Bò Hạnh Nhân",
                Gia = 45000,
                GiaGoc = 55000,
                HinhAnh = "croissant.jpg",
                MoTa = "Croissant phủ sốt kem hạnh nhân béo ngậy và hạt hạnh nhân thái lát giòn rụm.",
                MoTaChiTiet = "Phiên bản nâng cấp đặc biệt của Croissant bơ truyền thống: bánh được quét đẫm một lớp kem hạnh nhân ngọt bùi (Frangipane) từ trong ra ngoài, sau đó rắc ngập tràn hạnh nhân lát nướng thơm vàng giòn rụm.",
                ThanhPhan = "Bột mì Pháp, bơ lạt nguyên chất, bột hạnh nhân, hạnh nhân lát sấy giòn, đường bột trang trí.",
                BaoQuan = "Bảo quản ở nhiệt độ phòng trong 24 giờ hoặc ngăn mát tủ lạnh 3 ngày.",
                KichThuoc = "Trọng lượng 110g / chiếc",
                Sao = 5,
                DaBan = 176,
                SoLuongTon = 20,
                Hot = false,
                DanhMuc = dmPastry
            };
            var sp8 = new SanPham
            {
                TenSanPham = "Bánh Kem Dâu Phô Mai Tươi",
                Gia = 260000,
                GiaGoc = 300000,
                HinhAnh = "banh-kem-dau-tay.jpg",
                MoTa = "Sự kết hợp quyến rũ giữa kem phô mai béo ngậy và mứt dâu tây chua thanh.",
                MoTaChiTiet = "Dành cho những bạn thích vị phô mai đậm đà nhưng không hề bị ngấy. Cốt bánh vani xen lẫn lớp phô mai kem mịn màng và dâu tươi cắt hạt lựu, mang đến cảm giác tan chảy ngay khi thưởng thức miếng đầu tiên.",
                ThanhPhan = "Cream cheese cao cấp, kem tươi động vật, dâu tây tươi, sốt dâu nấu thủ công, cốt bông lan mềm mịn.",
                BaoQuan = "Bảo quản tủ lạnh từ 2 - 5°C. Hạn sử dụng trong 48 giờ.",
                KichThuoc = "Có size 16cm và 20cm",
                Sao = 5,
                DaBan = 145,
                SoLuongTon = 8,
                Hot = false,
                DanhMuc = dmKem
            };
            ThemPhanLoai(sp1, "16cm (4 - 6 người)", 250000, 290000, 15, 150);
            ThemPhanLoai(sp1, "20cm (6 - 8 người)", 350000, 390000, 8, 50);
            ThemPhanLoai(sp1, "24cm (8 - 12 người)", 450000, 490000, 5, 18);
            sp1.Gia = 250000;
            sp1.GiaGoc = 290000;
            sp1.SoLuongTon = 28;
            sp1.DaBan = 218;

            ThemPhanLoai(sp2, "Mặc định", sp2.Gia, sp2.GiaGoc, sp2.SoLuongTon, sp2.DaBan);
            ThemPhanLoai(sp3, "Hộp 6 chiếc", sp3.Gia, sp3.GiaGoc, sp3.SoLuongTon, sp3.DaBan);
            ThemPhanLoai(sp4, "Cúp 120g", sp4.Gia, sp4.GiaGoc, sp4.SoLuongTon, sp4.DaBan);

            ThemPhanLoai(sp5, "18cm (6 - 8 người)", 280000, 320000, 10, 160);
            ThemPhanLoai(sp5, "22cm (8 - 12 người)", 380000, 420000, 6, 38);
            sp5.Gia = 280000;
            sp5.GiaGoc = 320000;
            sp5.SoLuongTon = 16;
            sp5.DaBan = 198;

            ThemPhanLoai(sp6, "Hộp 150g", sp6.Gia, sp6.GiaGoc, sp6.SoLuongTon, sp6.DaBan);
            ThemPhanLoai(sp7, "Mặc định", sp7.Gia, sp7.GiaGoc, sp7.SoLuongTon, sp7.DaBan);

            ThemPhanLoai(sp8, "16cm (4 - 6 người)", 260000, 300000, 8, 115);
            ThemPhanLoai(sp8, "20cm (6 - 8 người)", 360000, 400000, 4, 30);
            sp8.Gia = 260000;
            sp8.GiaGoc = 300000;
            sp8.SoLuongTon = 12;
            sp8.DaBan = 145;

            db.SanPhams.Add(sp1);
            db.SanPhams.Add(sp2);
            db.SanPhams.Add(sp3);
            db.SanPhams.Add(sp4);
            db.SanPhams.Add(sp5);
            db.SanPhams.Add(sp6);
            db.SanPhams.Add(sp7);
            db.SanPhams.Add(sp8);

            var dh1 = new DonHang
            {
                NguoiDung = khach,
                NgayDat = new DateTime(2026, 10, 10, 14, 30, 0),
                HoTenNguoiNhan = "Trần Mai Anh",
                SoDienThoai = "0918123456",
                DiaChiGiao = "Số 45 Lê Duẩn, Bến Nghé, Quận 1, TP. Hồ Chí Minh",
                GhiChu = "Vui lòng vẽ chữ 'Chúc mừng sinh nhật Mẹ' lên bánh kem giúp mình nhé!",
                MaVoucher = "SWEET20",
                PhuongThucThanhToan = "Chuyển khoản QR Ngân hàng",
                TrangThaiThanhToan = TrangThaiThanhToan.DaThanhToan,
                TrangThai = 4,
                PhiShip = 25000,
                GiamGia = 20000,
                TongTien = 320000
            };
            var plSp1 = sp1.PhanLoais.First();
            var plSp6 = sp6.PhanLoais.First();
            dh1.ChiTietDonHangs.Add(new ChiTietDonHang
            {
                SanPham = sp1,
                PhanLoai = plSp1,
                TenSanPham = sp1.TenSanPham,
                TenPhanLoai = plSp1.TenPhanLoai,
                Gia = plSp1.Gia,
                HinhAnh = sp1.HinhAnh,
                SoLuong = 1,
                ThanhTien = plSp1.Gia
            });
            dh1.ChiTietDonHangs.Add(new ChiTietDonHang
            {
                SanPham = sp6,
                PhanLoai = plSp6,
                TenSanPham = sp6.TenSanPham,
                TenPhanLoai = plSp6.TenPhanLoai,
                Gia = plSp6.Gia,
                HinhAnh = sp6.HinhAnh,
                SoLuong = 1,
                ThanhTien = plSp6.Gia
            });

            var dh2 = new DonHang
            {
                NguoiDung = khach,
                NgayDat = new DateTime(2026, 10, 12, 9, 15, 0),
                HoTenNguoiNhan = "Nguyễn Văn Tuấn",
                SoDienThoai = "0909876543",
                DiaChiGiao = "120 Điện Biên Phủ, Phường 15, Quận Bình Thạnh, TP. Hồ Chí Minh",
                GhiChu = "Giao trước 11h trưa để kịp liên hoan văn phòng",
                PhuongThucThanhToan = "Tiền mặt khi nhận bánh (COD)",
                TrangThaiThanhToan = TrangThaiThanhToan.ChuaThanhToan,
                TrangThai = 2,
                PhiShip = 15000,
                GiamGia = 0,
                TongTien = 205000
            };
            var plSp2 = sp2.PhanLoais.First();
            var plSp3 = sp3.PhanLoais.First();
            dh2.ChiTietDonHangs.Add(new ChiTietDonHang
            {
                SanPham = sp2,
                PhanLoai = plSp2,
                TenSanPham = sp2.TenSanPham,
                TenPhanLoai = plSp2.TenPhanLoai,
                Gia = plSp2.Gia,
                HinhAnh = sp2.HinhAnh,
                SoLuong = 2,
                ThanhTien = plSp2.Gia * 2
            });
            dh2.ChiTietDonHangs.Add(new ChiTietDonHang
            {
                SanPham = sp3,
                PhanLoai = plSp3,
                TenSanPham = sp3.TenSanPham,
                TenPhanLoai = plSp3.TenPhanLoai,
                Gia = plSp3.Gia,
                HinhAnh = sp3.HinhAnh,
                SoLuong = 1,
                ThanhTien = plSp3.Gia
            });

            db.DonHangs.Add(dh1);
            db.DonHangs.Add(dh2);

            db.MaGiamGias.Add(new MaGiamGia
            {
                Code = "SWEET20",
                TieuDe = "Giảm 20.000 đ cho đơn từ 100.000 đ",
                LoaiGiam = MaGiamGia.LoaiSoTien,
                GiaTri = 20000,
                DonToiThieu = 100000,
                SoLuong = 100,
                NgayBatDau = new DateTime(2026, 1, 1),
                NgayKetThuc = new DateTime(2026, 12, 31, 23, 59, 59),
                DangHoatDong = true
            });
            db.MaGiamGias.Add(new MaGiamGia
            {
                Code = "FREESHIP",
                TieuDe = "Ưu đãi 20.000 đ cho đơn từ 150.000 đ",
                LoaiGiam = MaGiamGia.LoaiSoTien,
                GiaTri = 20000,
                DonToiThieu = 150000,
                SoLuong = 80,
                NgayBatDau = new DateTime(2026, 1, 1),
                NgayKetThuc = new DateTime(2026, 12, 31, 23, 59, 59),
                DangHoatDong = true
            });
            db.MaGiamGias.Add(new MaGiamGia
            {
                Code = "SINHNHAT",
                TieuDe = "Sinh nhật vui vẻ - giảm 10% tối đa 50.000 đ",
                LoaiGiam = MaGiamGia.LoaiPhanTram,
                GiaTri = 10,
                GiamToiDa = 50000,
                DonToiThieu = 200000,
                SoLuong = 50,
                NgayBatDau = new DateTime(2026, 1, 1),
                NgayKetThuc = new DateTime(2026, 12, 31, 23, 59, 59),
                DangHoatDong = true
            });

            db.DanhGias.Add(new DanhGia
            {
                SanPham = sp1,
                NguoiDung = khach,
                Sao = 5,
                NoiDung = "Bánh tươi, kem nhẹ không ngấy, giao đúng giờ. Cả nhà mình rất thích!",
                NgayDanhGia = new DateTime(2026, 10, 11, 9, 0, 0),
                DaDuyet = true
            });
            db.DanhGias.Add(new DanhGia
            {
                SanPham = sp2,
                NguoiDung = khach,
                Sao = 5,
                NoiDung = "Croissant giòn thơm bơ, ăn kèm cà phê rất hợp.",
                NgayDanhGia = new DateTime(2026, 10, 13, 10, 30, 0),
                DaDuyet = true
            });
            db.DanhGias.Add(new DanhGia
            {
                SanPham = sp6,
                NguoiDung = khach,
                Sao = 4,
                NoiDung = "Vị cà phê đậm, hơi ngọt với mình nhưng nhìn chung ngon.",
                NgayDanhGia = new DateTime(2026, 10, 15, 15, 0, 0),
                DaDuyet = false
            });

            db.LienHes.Add(new LienHe
            {
                HoTen = "Nguyễn Thu Hà",
                Email = "thuha@gmail.com",
                NoiDung = "Mình muốn đặt một bánh kem 20cm có chữ Happy Birthday, giao chiều thứ 7.",
                Loai = LienHe.LoaiLienHe,
                NgayGui = new DateTime(2026, 10, 16, 8, 0, 0),
                DaXuLy = false
            });
            db.LienHes.Add(new LienHe
            {
                HoTen = "Khách nhận tin",
                Email = "nhantin@gmail.com",
                NoiDung = "Đăng ký nhận tin khuyến mãi",
                Loai = LienHe.LoaiNhanTin,
                NgayGui = new DateTime(2026, 10, 17, 9, 30, 0),
                DaXuLy = true
            });

            db.LichSuNhapKhoes.Add(new LichSuNhapKho
            {
                PhanLoai = plSp1,
                SoLuong = 10,
                NgayNhap = new DateTime(2026, 10, 9, 7, 0, 0),
                GhiChu = "Nhập bánh dâu tây đầu tuần"
            });
            db.LichSuNhapKhoes.Add(new LichSuNhapKho
            {
                PhanLoai = plSp2,
                SoLuong = 20,
                NgayNhap = new DateTime(2026, 10, 9, 7, 30, 0),
                GhiChu = "Nhập croissant cho bữa sáng"
            });

            db.SaveChanges();
        }
    }
}
