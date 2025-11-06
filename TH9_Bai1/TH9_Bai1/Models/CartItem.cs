using System;
using System.Linq;

namespace TH9_Bai1.Models
{
    public class CartItem
    {
        public int iMaSach { get; set; }
        public string sTenSach { get; set; }
        public string sAnhBia { get; set; }
        public decimal dDonGia { get; set; } // Dùng decimal cho tiền tệ
        public int iSoLuong { get; set; }
        public decimal dThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        // Hàm tạo (Constructor) đã được sửa
        public CartItem(int MaSach)
        {
            // Dùng Model1 (DbContext) của bạn
            Model1 data = new Model1();
            // Dùng bảng Sach của bạn
            Sach sach = data.Saches.SingleOrDefault(n => n.MaSach == MaSach);
            if (sach != null)
            {
                iMaSach = MaSach;
                sTenSach = sach.TenSach;
                sAnhBia = sach.AnhBia;
                dDonGia = decimal.Parse(sach.GiaBan.ToString()) ; 
                iSoLuong = 1;
            }
        }
    }
}