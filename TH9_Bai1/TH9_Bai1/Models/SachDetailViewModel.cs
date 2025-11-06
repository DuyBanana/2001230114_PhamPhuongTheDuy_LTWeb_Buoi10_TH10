using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TH9_Bai1.Models
{
    public class SachDetailViewModel
    {
        // 1. Sách chính đang xem
        public Sach SachHienTai { get; set; }

        // 2. Danh sách sách cùng chủ đề
        public List<Sach> SachCungChuDe { get; set; }

        // 3. Danh sách sách cùng nhà xuất bản
        public List<Sach> SachCungNXB { get; set; }
    }
}