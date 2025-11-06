--TẠO DATABASE QL_Sach--
CREATE DATABASE QL_Sach;

--SỬ DỤNG DATABASE--
USE QL_Sach;

--TẠO CÁC BẢNG--
CREATE TABLE TacGia (
    MaTacGia INT IDENTITY(1, 1) PRIMARY KEY,
    TenTacGia NVARCHAR(100),
    DiaChi NVARCHAR(200),
    TieuSu NVARCHAR(MAX),
    DienThoai NVARCHAR(20)
);

CREATE TABLE NhaXuatBan (
    MaNXB INT IDENTITY(1, 1) PRIMARY KEY,
    TenNXB NVARCHAR(100),
    Diachi NVARCHAR(200),
    DienThoai NVARCHAR(20)
);

CREATE TABLE ChuDe (
    MaChuDe INT IDENTITY(1, 1) PRIMARY KEY,
    TenChuDe NVARCHAR(100)
);

CREATE TABLE Sach (
    MaSach INT IDENTITY(1, 1) PRIMARY KEY,
    TenSach NVARCHAR(100),
    GiaBan DECIMAL(18,2),
    MoTa NVARCHAR(MAX),
	NgayCapNhat DATE,
    AnhBia NVARCHAR(200),
    SoLuongTon INT,
    MaChuDe INT,
    MaNXB INT,
    CONSTRAINT FK_S_CD FOREIGN KEY (MaChuDe) REFERENCES ChuDe(MaChuDe),
    CONSTRAINT FK_S_NXB FOREIGN KEY (MaNXB) REFERENCES NhaXuatBan(MaNXB)
);

CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1, 1) PRIMARY KEY,
    HoTen NVARCHAR(100),
	NgaySinh DATE,
	GioiTinh NVARCHAR(5),
	DienThoai NVARCHAR(20),
    TaiKhoan NVARCHAR(50),
    MatKhau NVARCHAR(50),
	Email NVARCHAR(100),
    DiaChi NVARCHAR(200)
);

CREATE TABLE DonHang (
    MaDonHang INT IDENTITY(1, 1) PRIMARY KEY,
	NgayGiao DATE,
    NgayDat DATE,
	DaThanhToan BIT,
    TinhTrangGiaoHang NVARCHAR(50),
    MaKH INT,
    CONSTRAINT FK_DH_KH FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

CREATE TABLE ChiTietDonHang (
    MaDonHang INT,
    MaSach INT,
    SoLuong INT,
    DonGia DECIMAL(18, 2),
    PRIMARY KEY (MaDonHang, MaSach),
    CONSTRAINT FK_CTDH_DH FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    CONSTRAINT FK_CTDH_S FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);

CREATE TABLE ThamGia (
    MaSach INT,
    MaTacGia INT,
	ViTri NVARCHAR(100),
	VaiTro NVARCHAR(100),
    PRIMARY KEY (MaTacGia, MaSach),
    CONSTRAINT FK_THG_TG FOREIGN KEY (MaTacGia) REFERENCES TacGia(MaTacGia),
    CONSTRAINT FK_THG_S FOREIGN KEY (MaSach) REFERENCES Sach(MaSach)
);

--NHẬP LIỆU CÁC BẢNG--
INSERT INTO TacGia (TenTacGia, DiaChi, TieuSu, DienThoai) VALUES 
(N'Phạm Duy', N'TP.HCM', N'Nhạc sĩ nổi tiếng, tác giả của nhiều ca khúc và sách nhạc lý.', '0909000001'),
(N'Đoàn Thị Thu Hà', N'Hà Nội', N'Tác giả nhiều giáo trình về công nghệ thông tin.', '0988999123'),
(N'Nguyễn Ngọc Ký', N'Hà Nội', N'Nhà giáo nghị lực phi thường, tác giả nhiều tác phẩm về giáo dục.', '0912233445'),
(N'Vũ Hồng Sơn', N'TP.HCM', N'Tác giả các tài liệu du lịch và văn hóa Việt Nam.', '0935222333'),
(N'Nguyễn Quang Hưng', N'Đà Nẵng', N'Giảng viên, tác giả về kỹ thuật và cơ học ứng dụng.', '0919333444'),
(N'Lê Minh Tuấn', N'Hải Phòng', N'Tác giả viết sách phổ biến kiến thức vật lý.', '0908777666'),
(N'Nguyễn Nhật Ánh', N'TP.HCM', N'Nhà văn nổi tiếng chuyên viết truyện về tuổi học trò và xã hội.', '0912456789');

INSERT INTO NhaXuatBan(TenNXB, DiaChi, DienThoai) VALUES 
(N'Đại học quốc gia', N'86/2 Nguyễn Đình Chiểu, Quận 1, TP.HCM', '02838297123'),
(N'Khoa học & Kỹ thuật', N'70 Trần Hưng Đạo, Quận Hoàn Kiếm, Hà Nội', '02438222456'),
(N'Kim Đồng',N'55 Quang Trung, Quận Hai Bà Trưng, Hà Nội', '02438223095'),
(N'NXB Trẻ', N'161B Lý Chính Thắng, Quận 3, TP.HCM', '02839316289'),
(N'NXB Hồng Đức', N'76 Lê Lai, Quận 1, TP.HCM', '02838284567'),
(N'NXB Lao động - Xã hội', N'175 Giảng Võ, Quận Đống Đa, Hà Nội', '02435120224'),
(N'NXB Phụ nữ', N'39 Hàng Chuối, Quận Hai Bà Trưng, Hà Nội', '02439716707');

INSERT INTO ChuDe (TenChuDe) VALUES 
(N'Âm nhạc'),
(N'Công nghệ thông tin'),
(N'Danh nhân'),
(N'Du lịch'),
(N'Khoa học kỹ thuật'),
(N'Khoa học vật lý'),
(N'Khoa học xã hội');

INSERT INTO Sach (TenSach, GiaBan, MoTa, NgayCapNhat, AnhBia, SoLuongTon, MaChuDe, MaNXB) VALUES 
(N'Lý Thuyết Âm Nhạc Cơ Bản', 95000, N'Lý Thuyết Âm Nhạc Cơ Bản là cuốn sách nhập môn giúp người đọc làm quen với các khái niệm nền tảng trong âm nhạc như cao độ, trường độ, nhịp, gam, hợp âm và cách đọc – viết nốt nhạc. Sách được biên soạn bởi nhạc sĩ Phạm Duy với lối trình bày rõ ràng, có ví dụ minh họa và bài tập thực hành, rất phù hợp cho học sinh, sinh viên và người yêu nhạc muốn tìm hiểu chuyên sâu hơn về nhạc lý.', '2024-02-01', N'amnhac.jpg', 40, 1, 5),
(N'Hòa Âm Phối Khí Cơ Bản', 115000, N'“Hòa Âm Phối Khí Cơ Bản” là cuốn giáo trình hướng dẫn người học từ những khái niệm nền tảng về hòa âm, cách xây dựng hợp âm, chuyển điệu, đến kỹ thuật phối khí cho các nhạc cụ hiện đại. Sách trình bày theo lối dễ hiểu, có hệ thống bài tập và ví dụ minh họa được biên soạn công phu, giúp người đọc không chỉ nắm vững lý thuyết mà còn áp dụng hiệu quả trong sáng tác và dàn dựng âm nhạc. Đây là tài liệu hữu ích cho sinh viên nhạc viện, giảng viên và những ai yêu thích sáng tạo âm thanh.', '2024-09-10', N'hoaam.jpg', 30, 1, 5),
(N'Lập Trình Web Với ASP.NET MVC', 140000, N'“Lập Trình Web Với ASP.NET MVC” cung cấp cho người học cái nhìn toàn diện về quy trình xây dựng ứng dụng web theo mô hình MVC của Microsoft. Nội dung bao gồm các chủ đề như routing, view engine, xử lý form, Entity Framework, quản lý session, xác thực người dùng và triển khai ứng dụng thực tế. Ngoài ra, sách còn có các ví dụ chi tiết và hướng dẫn từng bước, giúp sinh viên, kỹ sư phần mềm dễ dàng nắm bắt và vận dụng để xây dựng những website động, chuyên nghiệp và an toàn.','2024-09-15', N'aspnetmvc.jpg', 50, 2, 2),
(N'Kỹ Thuật Lập Trình C', 120000, N'Cuốn “Kỹ Thuật Lập Trình C” được biên soạn nhằm cung cấp nền tảng vững chắc về ngôn ngữ lập trình C cho sinh viên và người học CNTT. Nội dung bao gồm cú pháp, cấu trúc dữ liệu, xử lý file, con trỏ và các kỹ thuật lập trình nâng cao. Sách không chỉ trình bày lý thuyết mà còn có ví dụ minh họa và bài tập ứng dụng thực tế, giúp người đọc dễ dàng tiếp cận và vận dụng.', '2024-03-10', N'laptrinhc.jpg', 70, 2, 2),
(N'Bác Hồ Với Thanh Niên', 90000, N'Tác phẩm “Bác Hồ Với Thanh Niên” tập hợp những bài viết, lời dạy và câu chuyện chân thực về Chủ tịch Hồ Chí Minh – người luôn dành tình cảm, niềm tin sâu sắc cho thế hệ trẻ Việt Nam. Qua từng trang sách, người đọc cảm nhận được tư tưởng của Người về đạo đức, học tập, lao động và khát vọng cống hiến. Cuốn sách không chỉ là tài liệu giáo dục quý báu mà còn là nguồn cảm hứng bất tận cho thanh niên hôm nay trong hành trình xây dựng đất nước giàu mạnh, văn minh.','2024-09-20', N'bacho.jpg', 40, 3, 1),
(N'Tấm Gương Nghị Lực - Nguyễn Ngọc Ký', 80000, N'Tác phẩm “Tấm Gương Nghị Lực – Nguyễn Ngọc Ký” kể lại câu chuyện cảm động về thầy giáo Nguyễn Ngọc Ký – người vượt qua khuyết tật, viết chữ bằng chân và trở thành biểu tượng của nghị lực sống. Cuốn sách truyền cảm hứng mạnh mẽ, khơi dậy niềm tin, ý chí và tinh thần vượt khó cho mọi thế hệ độc giả.', '2023-11-20', N'danhnhan.jpg', 55, 3, 1),
(N'Khám Phá Ẩm Thực Việt', 98000, N'“Khám Phá Ẩm Thực Việt” là hành trình đưa bạn đến với thế giới hương vị đa dạng và phong phú của ba miền Bắc – Trung – Nam. Mỗi chương giới thiệu những món ăn đặc trưng, câu chuyện văn hóa phía sau, cùng hướng dẫn chế biến chi tiết để độc giả có thể tự tay thực hiện. Ngoài ra, sách còn chia sẻ góc nhìn về sự giao thoa ẩm thực Việt với thế giới, qua đó tôn vinh bản sắc dân tộc và tinh hoa ẩm thực Việt Nam trên bản đồ quốc tế.', '2024-09-25', N'amthucvn.jpg', 55, 4, 4),
(N'Cẩm Nang Du Lịch Việt Nam', 95000, N'Cẩm Nang Du Lịch Việt Nam là bộ hướng dẫn chi tiết dành cho du khách muốn khám phá vẻ đẹp đất nước hình chữ S. Sách giới thiệu những điểm đến nổi tiếng như Hạ Long, Huế, Đà Nẵng, Nha Trang, Sài Gòn, cùng gợi ý về ẩm thực, văn hóa, phương tiện di chuyển và các mẹo du lịch an toàn, tiết kiệm. Đây là tài liệu hữu ích cho cả khách trong nước và quốc tế.', '2024-04-25', N'dulichvn.jpg', 45, 4, 4),
(N'Kỹ Thuật Điện Cơ Bản', 125000, N'“Kỹ Thuật Điện Cơ Bản” là giáo trình dành cho sinh viên các ngành kỹ thuật điện – điện tử, cơ khí và công nghiệp. Sách hệ thống hóa kiến thức nền tảng về mạch điện, dòng điện xoay chiều, linh kiện điện tử, máy biến áp và động cơ điện. Nội dung được minh họa bằng hình ảnh, sơ đồ và bài tập thực tế, giúp người đọc hiểu rõ nguyên lý vận hành của các thiết bị điện và ứng dụng trong sản xuất công nghiệp. Đây là tài liệu chuẩn cho các khóa học kỹ thuật cơ sở.', '2024-10-01', N'dienco.jpg', 60, 5, 6),
(N'Cơ Học Ứng Dụng', 135000, N'“Cơ Học Ứng Dụng” là giáo trình dành cho sinh viên ngành cơ khí, xây dựng và kỹ thuật công nghiệp. Sách trình bày chi tiết các nguyên lý cơ học, định luật Newton, ma sát, chuyển động quay, động lực học và phương pháp giải bài toán kỹ thuật. Nội dung được biên soạn khoa học, có ví dụ minh họa và bài tập thực hành giúp người học áp dụng trong thực tế.', '2024-06-12', N'cohoc.jpg', 60, 5, 6),
(N'Khám Phá Vũ Trụ', 135000, N'“Khám Phá Vũ Trụ” mở ra cánh cửa đưa bạn đến với không gian bao la của vũ trụ. Cuốn sách giải thích các hiện tượng thiên văn như hố đen, siêu tân tinh, hành tinh, sao băng và những phát hiện khoa học mới nhất về nguồn gốc của vũ trụ. Với lối viết sinh động, hình ảnh minh họa ấn tượng, tác phẩm không chỉ dành cho học sinh yêu thích khoa học mà còn là tài liệu truyền cảm hứng cho bất kỳ ai đam mê tìm hiểu bí ẩn ngoài không gian.', '2024-10-05', N'vutru.jpg', 45, 6, 3),
(N'Vật Lý Lý Thú', 110000, N'“Vật Lý Lý Thú” mang đến cho người đọc một góc nhìn mới mẻ, sinh động về thế giới vật lý quanh ta. Thông qua các thí nghiệm vui, câu chuyện thực tế và kiến thức phổ thông, sách giúp người đọc hiểu rõ hơn về các hiện tượng như lực hấp dẫn, phản xạ ánh sáng, điện từ, và chuyển động sóng. Phù hợp với học sinh, giáo viên và người yêu khoa học.', '2024-05-30', N'vatlylythu.jpg', 65, 6, 3),
(N'Tâm Lý Học Ứng Dụng Trong Đời Sống', 118000, N'“Tâm Lý Học Ứng Dụng Trong Đời Sống” giúp người đọc hiểu sâu hơn về cơ chế hành vi, cảm xúc và cách con người phản ứng trong các mối quan hệ xã hội. Thông qua ví dụ thực tế và phân tích khoa học, tác giả chỉ ra những phương pháp kiểm soát cảm xúc, xây dựng giao tiếp hiệu quả, quản lý stress và nâng cao chất lượng cuộc sống. Cuốn sách phù hợp cho mọi đối tượng, đặc biệt là người làm công tác giáo dục, tư vấn tâm lý và quản lý nhân sự.','2024-10-10', N'tamly.jpg', 70, 7, 7),
(N'Mắt Biếc', 85000, N'“Mắt Biếc” là một trong những tiểu thuyết nổi tiếng nhất của nhà văn Nguyễn Nhật Ánh, kể về mối tình đầu đầy trong sáng nhưng nhiều day dứt của chàng trai Ngạn dành cho cô bạn thuở nhỏ Hà Lan. Tác phẩm phản ánh tâm lý tuổi trẻ, tình yêu và nỗi cô đơn, với giọng văn nhẹ nhàng, sâu sắc, giàu cảm xúc, chạm đến trái tim người đọc.', '2024-07-01', N'matbiec.jpg', 50, 7, 7);

INSERT INTO KhachHang (HoTen, NgaySinh, GioiTinh, DienThoai, TaiKhoan, MatKhau, Email, DiaChi) VALUES
(N'Nguyễn Thị Hoa', '1998-05-12', N'Nữ', '0905123456', N'hoant', N'123456', N'hoant@gmail.com', N'25 Nguyễn Trãi, Quận 1, TP.HCM'),
(N'Trần Văn Minh', '1995-09-23', N'Nam', '0912123456', N'minhtv', N'abcdef', N'minhtv@gmail.com', N'12 Lý Thường Kiệt, Quận 10, TP.HCM'),
(N'Lê Hồng Phúc', '2000-03-15', N'Nam', '0977234567', N'phuclh', N'pass123', N'phuclh@gmail.com', N'88 Hai Bà Trưng, Quận 3, TP.HCM'),
(N'Phạm Thị Mai', '1999-11-05', N'Nữ', '0968345678', N'maipt', N'654321', N'maipt@gmail.com', N'33 Trần Hưng Đạo, Quận Hoàn Kiếm, Hà Nội'),
(N'Võ Thanh Tùng', '1997-07-19', N'Nam', '0909456789', N'tungvt', N'qwerty', N'tungvt@gmail.com', N'12 Hùng Vương, Quận Hải Châu, Đà Nẵng');

INSERT INTO DonHang (NgayGiao, NgayDat, DaThanhToan, TinhTrangGiaoHang, MaKH) VALUES
('2024-08-05', '2024-08-01', 1, N'Đã giao', 1),
('2024-08-10', '2024-08-06', 0, N'Đang giao', 2),
('2024-08-15', '2024-08-10', 1, N'Đã giao', 3),
('2024-08-20', '2024-08-15', 0, N'Chờ xử lý', 4),
('2024-08-25', '2024-08-20', 1, N'Đã giao', 5);

INSERT INTO ChiTietDonHang (MaDonHang, MaSach, SoLuong, DonGia) VALUES
(1, 7, 1, 85000),   
(1, 2, 1, 120000),     
(2, 4, 2, 95000),    
(3, 5, 1, 135000),     
(3, 6, 1, 110000),  
(4, 3, 1, 80000),      
(5, 1, 1, 95000);   

INSERT INTO ThamGia (MaSach, MaTacGia, ViTri, VaiTro) VALUES 
(1, 1, N'Tác giả', N'Biên soạn'),              
(2, 1, N'Tác giả', N'Biên soạn, hiệu đính'),   
(3, 2, N'Tác giả', N'Biên soạn giáo trình'),   
(4, 2, N'Tác giả', N'Biên soạn'),              
(5, 7, N'Tác giả', N'Sưu tầm, tổng hợp'),      
(6, 3, N'Nhân vật chính', N'Cung cấp tư liệu'),
(7, 4, N'Tác giả', N'Biên soạn, giới thiệu'),  
(8, 4, N'Tác giả', N'Biên tập nội dung'),   
(9, 5, N'Tác giả', N'Biên soạn'), 
(10, 5, N'Tác giả', N'Hiệu chỉnh nội dung'),   
(11, 6, N'Tác giả', N'Phổ biến kiến thức'), 
(12, 6, N'Tác giả', N'Biên soạn'),             
(13, 7, N'Tác giả', N'Nghiên cứu và tổng hợp'),
(14, 7, N'Tác giả', N'Sáng tác, viết chính'); 

SELECT*FROM TacGia;
SELECT*FROM NhaXuatBan;
SELECT*FROM ChuDe;
SELECT*FROM Sach;
SELECT*FROM KhachHang;
SELECT*FROM DonHang;
SELECT*FROM ChiTietDonHang;
SELECT*FROM ThamGia;



