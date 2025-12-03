using System.ComponentModel.DataAnnotations;

namespace NGHIENCUUKHOAHOC.Models
{
    public class GiaoTrinh
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tên giáo trình / tài liệu")]
        public string TenGiaoTrinh { get; set; }

        [Display(Name = "Loại tài liệu")]
        public string LoaiTaiLieu { get; set; }

        [Display(Name = "Năm biên soạn")]
        public int NamBienSoan { get; set; }

        [Display(Name = "Tình trạng xuất bản")]
        public string TinhTrangXuatBan { get; set; }

        // 1 giáo trình → nhiều tác giả
        public ICollection<DongGopTacGia>? DanhSachTacGia { get; set; }

        // 1 giáo trình → nhiều tiến độ
        public ICollection<TienDoBienSoan>? TienDoBienSoan { get; set; }
    }
}
