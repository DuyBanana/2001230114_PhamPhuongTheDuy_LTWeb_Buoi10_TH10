using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TH9_Bai1.Models
{
    public class SachTheoChuDeViewModel
    {
        // Dùng để hiển thị tên chủ đề (ví dụ: "Sách Công nghệ thông tin")
        public string TenChuDe { get; set; }

        // Danh sách các cuốn sách thuộc chủ đề đó
        public List<Sach> DanhSachSach { get; set; }
    }
}