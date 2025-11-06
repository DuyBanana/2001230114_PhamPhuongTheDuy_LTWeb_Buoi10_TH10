using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TH9_Bai1.Models
{
    public class SachTheoNXBViewModel
    {
        // Dùng để hiển thị tên NXB
        public string TenNXB { get; set; }

        // Danh sách các cuốn sách thuộc NXB đó
        public List<Sach> DanhSachSach { get; set; }
    }
}