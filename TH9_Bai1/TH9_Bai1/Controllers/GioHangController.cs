using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TH9_Bai1.Models; // Quan trọng

namespace TH9_Bai1.Controllers
{
    public class GioHangController : Controller
    {
        Model1 data = new Model1(); // DbContext của bạn

        // --- CÁC HÀM XỬ LÝ CHÍNH ---

        // Hàm nội bộ để lấy giỏ hàng từ Session
        private GioHang LayGioHang()
        {
            GioHang gh = (GioHang)Session["gh"];
            if (gh == null)
            {
                gh = new GioHang();
                Session["gh"] = gh;
            }
            return gh;
        }

        // Action Thêm Mặt Hàng
        public ActionResult ThemMatHang(int maSach)
        {
            GioHang gh = LayGioHang();
            gh.Them(maSach);
            // Chuyển hướng đến trang Xem Giỏ Hàng
            return RedirectToAction("XemGioHang");
        }

        // Action Xem Giỏ Hàng
        public ActionResult XemGioHang()
        {
            GioHang gh = LayGioHang();
            // Lấy KhachHang từ Session (lúc đăng nhập đã lưu)
            KhachHang kh = (KhachHang)Session["User"];

            // Tạo 1 ViewModel để gửi cả 2 đối tượng
            GioHangViewModel viewModel = new GioHangViewModel
            {
                Cart = gh,
                Customer = kh // Có thể là null nếu chưa đăng nhập
            };

            return View(viewModel);
        }

        // Action Xóa Mặt Hàng
        public ActionResult XoaMatHang(int maSach)
        {
            GioHang gh = LayGioHang();
            gh.Xoa(maSach);
            return RedirectToAction("XemGioHang");
        }

        // Action Cập Nhật Số Lượng
        [HttpPost]
        public ActionResult CapNhatGioHang(int maSach, int soLuong)
        {
            GioHang gh = LayGioHang();
            if (soLuong > 0)
            {
                gh.CapNhat(maSach, soLuong);
            }
            return RedirectToAction("XemGioHang");
        }

        // Action Đặt Hàng (Xử lý khi nhấn nút "Đồng ý đặt hàng")
        [HttpPost]
        public ActionResult DatHang(FormCollection collection)
        {
            KhachHang kh = (KhachHang)Session["User"];
            GioHang gh = LayGioHang();

            // Nếu chưa đăng nhập, chuyển về trang Đăng nhập
            if (kh == null)
            {
                return RedirectToAction("Login", "Home");
            }
            // Nếu giỏ hàng rỗng, về trang chủ
            if (gh.list.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            // Lấy ngày giao từ Form
            DateTime ngayGiao = DateTime.Parse(collection["txtdate"]);

            // 1. Tạo mới Đơn Hàng
            DonHang dh = new DonHang();
            dh.MaKH = kh.MaKH;
            dh.NgayDat = DateTime.Now;
            dh.NgayGiao = ngayGiao;
            dh.DaThanhToan = false; // Mặc định là chưa thanh toán
            dh.TinhTrangGiaoHang = "Chờ xử lý"; // Mặc định

            data.DonHangs.Add(dh);
            data.SaveChanges(); // Lưu để lấy được MaDonHang

            // 2. Thêm Chi Tiết Đơn Hàng (lấy từ giỏ hàng)
            foreach (var item in gh.list)
            {
                ChiTietDonHang ctdh = new ChiTietDonHang();
                ctdh.MaDonHang = dh.MaDonHang;
                ctdh.MaSach = item.iMaSach;
                ctdh.SoLuong = item.iSoLuong;
                ctdh.DonGia = item.dDonGia;
                data.ChiTietDonHangs.Add(ctdh);
            }

            data.SaveChanges(); // Lưu chi tiết đơn hàng

            // 3. Xóa giỏ hàng sau khi đặt
            Session["gh"] = null;

            return RedirectToAction("DatHangThanhCong");
        }

        // Trang xác nhận đặt hàng thành công
        public ActionResult DatHangThanhCong()
        {
            return View();
        }
    }
}