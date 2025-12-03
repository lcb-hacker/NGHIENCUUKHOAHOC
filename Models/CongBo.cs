using System.ComponentModel.DataAnnotations;

namespace NGHIENCUUKHOAHOC.Models
{
    public class CongBo
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tên công bố / bài báo")]
        public string TenCongBo { get; set; }

        [Display(Name = "Năm công bố")]
        public int NamCongBo { get; set; }

        [Display(Name = "Loại tạp chí / hội nghị")]
        public string LoaiTapChi { get; set; }

        [Display(Name = "ISSN / Chỉ số IF")]
        public string ChiSoKhoaHoc { get; set; }

        // Quan hệ  
        public ICollection<DongGopTacGia>? DanhSachTacGia { get; set; }
    }
}
