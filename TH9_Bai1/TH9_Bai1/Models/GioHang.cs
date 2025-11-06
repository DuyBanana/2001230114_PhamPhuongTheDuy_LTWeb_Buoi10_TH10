using System.Collections.Generic;
using System.Linq;

namespace TH9_Bai1.Models
{
    public class GioHang
    {
        public List<CartItem> list;

        public GioHang()
        {
            list = new List<CartItem>();
        }

        public int SoMatHang()
        {
            return list.Count;
        }

        public int TongSLHang()
        {
            return list.Sum(n => n.iSoLuong);
        }

        public decimal TongThanhTien()
        {
            return list.Sum(n => n.dThanhTien); // Dùng decimal
        }

        public int Them(int iMaSach)
        {
            CartItem sanpham = list.Find(n => n.iMaSach == iMaSach);
            if (sanpham == null) // Chưa có
            {
                CartItem sach = new CartItem(iMaSach);
                if (string.IsNullOrEmpty(sach.sTenSach)) // Kiểm tra xem có tìm thấy sách không
                    return -1;
                list.Add(sach);
                return 1;
            }
            else // Có rồi
            {
                sanpham.iSoLuong++;
                return 1;
            }
        }

        public void Xoa(int iMaSach)
        {
            CartItem sanpham = list.Find(n => n.iMaSach == iMaSach);
            if (sanpham != null)
            {
                list.Remove(sanpham);
            }
        }

        public void CapNhat(int iMaSach, int iSoLuongMoi)
        {
            CartItem sanpham = list.Find(n => n.iMaSach == iMaSach);
            if (sanpham != null && iSoLuongMoi > 0)
            {
                sanpham.iSoLuong = iSoLuongMoi;
            }
        }
    }
}