using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TH9_Bai1.Models
{
    public class SearchViewModel
    {
        [Display(Name = "Từ khóa (Tên sách)")]
        public string TuKhoa { get; set; }

        [Display(Name = "Chủ đề")]
        public int? MaChuDe { get; set; }

        [Display(Name = "Khoảng giá")]
        public string KhoangGia { get; set; } // Sẽ lưu giá trị như "0-100000"

        // === Dữ liệu hỗ trợ cho Form (Dropdown) ===

        // Dùng để đổ dữ liệu vào DropDownList Chủ Đề
        public SelectList DanhSachChuDe { get; set; }

        // === Kết quả tìm kiếm (Output) ===
        public List<Sach> KetQuaTimKiem { get; set; }

        // Constructor để khởi tạo danh sách
        public SearchViewModel()
        {
            KetQuaTimKiem = new List<Sach>();
        }
    }
}