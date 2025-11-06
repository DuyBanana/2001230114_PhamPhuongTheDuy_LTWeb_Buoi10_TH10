using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using TH9_Bai1.Models;
using System.Data.Entity;

namespace TH9_Bai1.Controllers
{
    public class HomeController : Controller
    {
      

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        Model1 data= new Model1();  
        public ActionResult DSMenu_ChuDe()
        {
            List<ChuDe> dsCD=data.ChuDes.Take(10).ToList();
            return PartialView(dsCD);
        }
        public ActionResult DSMenu_NXB()
        {
            List<NhaXuatBan> dsNXB = data.NhaXuatBans.ToList();
            return PartialView(dsNXB);
        }
        public ActionResult Index()
        {
            List<Sach> dsSach=data.Saches.OrderByDescending(s=>s.NgayCapNhat).Take(6).ToList();
            return View(dsSach);
        }
        public ActionResult XemChiTiet(int ? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // 1. Tìm sách chính theo id
            Sach sach = data.Saches.SingleOrDefault(s => s.MaSach == id);

            // Nếu không tìm thấy sách, trả về trang Not Found
            if (sach == null)
            {
                return HttpNotFound();
            }

            // 2. Tìm sách cùng chủ đề (loại trừ sách hiện tại, lấy 4 cuốn)
            List<Sach> sachCungChuDe = data.Saches
                .Where(s => s.MaChuDe == sach.MaChuDe && s.MaSach != id)
                .Take(4)
                .ToList();

            // 3. Tìm sách cùng nhà xuất bản (loại trừ sách hiện tại, lấy 4 cuốn)
            List<Sach> sachCungNXB = data.Saches
                .Where(s => s.MaNXB == sach.MaNXB && s.MaSach != id)
                .Take(4)
                .ToList();

            // 4. Tạo ViewModel và gán dữ liệu
            SachDetailViewModel viewModel = new SachDetailViewModel
            {
                SachHienTai = sach,
                SachCungChuDe = sachCungChuDe,
                SachCungNXB = sachCungNXB
            };

            // 5. Trả về View và truyền viewModel
            return View(viewModel);
        }
        public ActionResult HTSachTheoChuDe(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Tìm chủ đề dựa trên id
            ChuDe chuDe = data.ChuDes.Find(id);
            if (chuDe == null)
            {
                // Nếu không tìm thấy chủ đề, báo lỗi 404
                return HttpNotFound();
            }

            // Lấy tất cả sách thuộc chủ đề này
            List<Sach> dsSach = data.Saches
                .Where(s => s.MaChuDe == id)
                .OrderBy(s => s.TenSach) // Sắp xếp theo tên cho dễ nhìn
                .ToList();

            // Tạo ViewModel để gửi qua View
            SachTheoChuDeViewModel viewModel = new SachTheoChuDeViewModel
            {
                TenChuDe = chuDe.TenChuDe,
                DanhSachSach = dsSach
            };

            // Trả về View cùng với dữ liệu
            return View(viewModel);
        }
        public ActionResult HTSachTheoNXB(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Tìm chủ đề dựa trên id
            NhaXuatBan nxb = data.NhaXuatBans.Find(id);
            if (nxb == null)
            {
                // Nếu không tìm thấy chủ đề, báo lỗi 404
                return HttpNotFound();
            }

            // Lấy tất cả sách thuộc chủ đề này
            List<Sach> dsSach = data.Saches
                .Where(s => s.MaNXB == id)
                .OrderBy(s => s.TenSach) // Sắp xếp theo tên cho dễ nhìn
                .ToList();

            // Tạo ViewModel để gửi qua View
            SachTheoNXBViewModel viewModel = new SachTheoNXBViewModel
            {
                TenNXB = nxb.TenNXB,
                DanhSachSach = dsSach
            };

            // Trả về View cùng với dữ liệu
            return View(viewModel);
        }
       
        // 1. ACTION [GET] LOGIN: Hiển thị trang đăng nhập
        public ActionResult Login()
        {
            return View();
        }

        // 2. ACTION [POST] LOGIN: Xử lý thông tin đăng nhập
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Tìm khách hàng trong DB khớp với tài khoản và mật khẩu
                var user = data.KhachHangs.SingleOrDefault(kh =>
                                kh.TaiKhoan == model.TaiKhoan &&
                                kh.MatKhau == model.MatKhau);

                if (user != null)
                {
                    // Đăng nhập thành công
                    // Lưu thông tin người dùng vào Session
                    Session["User"] = user;
                    Session["UserName"] = user.HoTen; // Lấy tên để chào

                    return RedirectToAction("Index", "Home"); // Chuyển về trang chủ
                }
                else
                {
                    // Đăng nhập thất bại
                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }

            // Nếu model không hợp lệ hoặc đăng nhập sai, hiển thị lại form
            return View(model);
        }

        // 3. ACTION LOGOUT: Xóa Session và đăng xuất
        public ActionResult Logout()
        {
            Session.Clear(); // Xóa tất cả Session
            return RedirectToAction("Index", "Home"); // Chuyển về trang chủ
        }
        // 1. ACTION [GET] REGISTER: Hiển thị trang đăng ký
        public ActionResult Register()
        {
            return View();
        }

        // 2. ACTION [POST] REGISTER: Xử lý thông tin đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem Tài khoản hoặc Email đã tồn tại chưa
                var checkTaiKhoan = data.KhachHangs.FirstOrDefault(k => k.TaiKhoan == model.TaiKhoan);
                if (checkTaiKhoan != null)
                {
                    ModelState.AddModelError("TaiKhoan", "Tài khoản này đã tồn tại.");
                    return View(model);
                }

                var checkEmail = data.KhachHangs.FirstOrDefault(k => k.Email == model.Email);
                if (checkEmail != null)
                {
                    ModelState.AddModelError("Email", "Email này đã được sử dụng.");
                    return View(model);
                }

                // Nếu mọi thứ hợp lệ, tạo KhachHang mới
                KhachHang kh = new KhachHang();
                kh.HoTen = model.HoTen;
                kh.NgaySinh = model.NgaySinh;
                kh.GioiTinh = model.GioiTinh;
                kh.DienThoai = model.DienThoai;
                kh.TaiKhoan = model.TaiKhoan;
                kh.MatKhau = model.MatKhau; // **Lưu ý**: Sẽ an toàn hơn nếu bạn mã hóa (hash) mật khẩu này
                kh.Email = model.Email;
                kh.DiaChi = model.DiaChi;

                // Thêm vào CSDL
                data.KhachHangs.Add(kh);

                // Lưu thay đổi
                data.SaveChanges();

                // Đăng ký thành công, chuyển hướng đến trang đăng nhập
                return RedirectToAction("Login", "Home");
            }

            // Nếu model không hợp lệ, hiển thị lại form với lỗi
            return View(model);
        }

        private SelectList GetChuDeSelectList(object selectedValue = null)
        {
            return new SelectList(data.ChuDes.OrderBy(cd => cd.TenChuDe), "MaChuDe", "TenChuDe", selectedValue);
        }

        // 1. ACTION [GET] TimKiemNangCao: Hiển thị form tìm kiếm
        public ActionResult TimKiemNangCao()
        {
            // Tạo ViewModel và gán danh sách Chủ đề cho dropdown
            var viewModel = new SearchViewModel
            {
                DanhSachChuDe = GetChuDeSelectList()
            };
            return View(viewModel);
        }

        // 2. ACTION [POST] TimKiemNangCao: Xử lý tìm kiếm và trả về kết quả
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TimKiemNangCao(SearchViewModel viewModel)
        {
            // Bắt đầu truy vấn cơ sở dữ liệu từ bảng Saches
            IQueryable<Sach> query = data.Saches.AsQueryable();

            // 1. Lọc theo Từ Khóa (Tên Sách)
            if (!string.IsNullOrEmpty(viewModel.TuKhoa))
            {
                query = query.Where(s => s.TenSach.Contains(viewModel.TuKhoa));
            }

            // 2. Lọc theo Chủ Đề
            if (viewModel.MaChuDe.HasValue)
            {
                query = query.Where(s => s.MaChuDe == viewModel.MaChuDe.Value);
            }

            // 3. Lọc theo Khoảng Giá (dùng Radio Button)
            if (!string.IsNullOrEmpty(viewModel.KhoangGia))
            {
                switch (viewModel.KhoangGia)
                {
                    case "0-80000":
                        query = query.Where(s => s.GiaBan < 80000);
                        break;
                    case "80000-100000":
                        query = query.Where(s => s.GiaBan >= 80000 && s.GiaBan <= 100000);
                        break;
                    case "100000-150000":
                        query = query.Where(s => s.GiaBan > 100000 && s.GiaBan <= 150000);
                        break;
                    case "150000+":
                        query = query.Where(s => s.GiaBan > 150000);
                        break;
                }
            }

            // Thực thi truy vấn và gán kết quả
            viewModel.KetQuaTimKiem = query.ToList();

            // Gán lại danh sách Chủ đề để hiển thị lại dropdown sau khi POST
            viewModel.DanhSachChuDe = GetChuDeSelectList(viewModel.MaChuDe);

            // Trả về View với đầy đủ dữ liệu (tiêu chí đã nhập và kết quả)
            return View(viewModel);
        }
        public ActionResult TimKiem(string tuKhoa)
        {
            ViewBag.TuKhoa = tuKhoa;

            List<Sach> ketQuaTimKiem;

            if (string.IsNullOrEmpty(tuKhoa))
            {
                ketQuaTimKiem = new List<Sach>();
            }
            else
            {
               
                ketQuaTimKiem = data.Saches
                                 .Where(s => s.TenSach.ToLower().Contains(tuKhoa.ToLower()))
                                 .ToList();
            }

            return View(ketQuaTimKiem);
        }
        // 1. ACTION HIỂN THỊ DANH SÁCH (INDEX CỦA ADMIN)
        // (Đặt tên là QuanLySach để không trùng với Index() của người dùng)
        public ActionResult QuanLySach()
        {
            var dsSach = data.Saches.Include(s => s.ChuDe).Include(s => s.NhaXuatBan).ToList();
            return View(dsSach);
        }

        // 2. ACTION XEM CHI TIẾT (DETAILS CỦA ADMIN)
        // (Đặt tên là ChiTietSach để không trùng với XemChiTiet() của người dùng)
        public ActionResult ChiTietSach(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Sach sach = data.Saches.Include(s => s.ChuDe).Include(s => s.NhaXuatBan)
                                .FirstOrDefault(s => s.MaSach == id);
            if (sach == null)
            {
                return HttpNotFound();
            }
            return View(sach);
        }

        // 3. ACTION THÊM MỚI (GET)
        // (Sử dụng tên ThemMoiSachMoi để rõ ràng)
        public ActionResult ThemSachMoi()
        {
            // Tạo DropDownList cho Chủ Đề và NXB
            ViewBag.MaChuDe = new SelectList(data.ChuDes, "MaChuDe", "TenChuDe");
            ViewBag.MaNXB = new SelectList(data.NhaXuatBans, "MaNXB", "TenNXB");
            return View();
        }

        // 4. ACTION THÊM MỚI (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemSachMoi(Sach sach, HttpPostedFileBase HinhAnh)
        {
            if (ModelState.IsValid)
            {
                // Xử lý upload file Ảnh Bìa
                if (HinhAnh != null && HinhAnh.ContentLength > 0)
                {
                    try
                    {
                        string fileName = System.IO.Path.GetFileName(HinhAnh.FileName);
                        string path = System.IO.Path.Combine(Server.MapPath("~/Content/HinhAnhSP/"), fileName);
                        HinhAnh.SaveAs(path);
                        sach.AnhBia = fileName; // Lưu tên file vào CSDL
                    }
                    catch (Exception)
                    {
                        ModelState.AddModelError("", "Lỗi khi tải file lên!");
                    }
                }

                // Dùng phương thức từ Model1.cs bạn đã cung cấp
                data.InsertOnSubmit(sach);
                data.SubmitChanges();
                return RedirectToAction("QuanLySach"); // Chuyển về trang quản lý
            }

            // Nếu model không hợp lệ, tải lại DropDownList
            ViewBag.MaChuDe = new SelectList(data.ChuDes, "MaChuDe", "TenChuDe", sach.MaChuDe);
            ViewBag.MaNXB = new SelectList(data.NhaXuatBans, "MaNXB", "TenNXB", sach.MaNXB);
            return View(sach);
        }

        // 5. ACTION SỬA (GET)
        public ActionResult SuaSach(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Sach sach = data.Saches.Find(id);
            if (sach == null)
            {
                return HttpNotFound();
            }
            // Tạo DropDownList và chọn giá trị hiện tại
            ViewBag.MaChuDe = new SelectList(data.ChuDes, "MaChuDe", "TenChuDe", sach.MaChuDe);
            ViewBag.MaNXB = new SelectList(data.NhaXuatBans, "MaNXB", "TenNXB", sach.MaNXB);
            return View(sach);
        }

        // 6. ACTION SỬA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaSach(Sach sach, HttpPostedFileBase HinhAnh)
        {
            if (ModelState.IsValid)
            {
                var sachToUpdate = data.Saches.Find(sach.MaSach);
                if (sachToUpdate == null)
                {
                    return HttpNotFound();
                }

                // Cập nhật các trường
                sachToUpdate.TenSach = sach.TenSach;
                sachToUpdate.GiaBan = sach.GiaBan;
                sachToUpdate.MoTa = sach.MoTa;
                sachToUpdate.NgayCapNhat = sach.NgayCapNhat;
                sachToUpdate.SoLuongTon = sach.SoLuongTon;
                sachToUpdate.MaChuDe = sach.MaChuDe;
                sachToUpdate.MaNXB = sach.MaNXB;

                // Xử lý nếu có file ảnh mới
                if (HinhAnh != null && HinhAnh.ContentLength > 0)
                {
                    try
                    {
                        string fileName = System.IO.Path.GetFileName(HinhAnh.FileName);
                        string path = System.IO.Path.Combine(Server.MapPath("~/Content/HinhAnhSP/"), fileName);
                        HinhAnh.SaveAs(path);
                        sachToUpdate.AnhBia = fileName; // Cập nhật tên file ảnh mới
                    }
                    catch (Exception)
                    {
                        ModelState.AddModelError("", "Lỗi khi tải file lên!");
                    }
                }

                // Dùng phương thức từ Model1.cs
                data.UpdateOnSubmit(sachToUpdate);
                data.SubmitChanges();
                return RedirectToAction("QuanLySach"); // Chuyển về trang quản lý
            }

            // Nếu model không hợp lệ, tải lại DropDownList
            ViewBag.MaChuDe = new SelectList(data.ChuDes, "MaChuDe", "TenChuDe", sach.MaChuDe);
            ViewBag.MaNXB = new SelectList(data.NhaXuatBans, "MaNXB", "TenNXB", sach.MaNXB);
            return View(sach);
        }

        // 7. ACTION XÓA (GET) - Hiển thị trang xác nhận
        public ActionResult XoaSach(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Sach sach = data.Saches.Find(id);
            if (sach == null)
            {
                return HttpNotFound();
            }
            return View(sach);
        }

        // 8. ACTION XÓA (POST) - Thực hiện xóa sau khi xác nhận
        [HttpPost, ActionName("XoaSach")]
        [ValidateAntiForgeryToken]
        public ActionResult XoaSachConfirmed(int id)
        {
            Sach sach = data.Saches.Find(id);
            if (sach == null)
            {
                return HttpNotFound();
            }

            // Dùng phương thức từ Model1.cs
            data.DeleteOnSubmit(sach);
            data.SubmitChanges();
            return RedirectToAction("QuanLySach"); // Chuyển về trang quản lý
        }
    }
}