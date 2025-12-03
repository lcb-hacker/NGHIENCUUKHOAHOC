using System.ComponentModel.DataAnnotations;

namespace NGHIENCUUKHOAHOC.Models
{
    public class CanBo
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; }

        [Display(Name = "Chức vụ")]
        public string ChucVu { get; set; }

        [Display(Name = "Trình độ / Học vị")]
        public string TrinhDo { get; set; }

        [Display(Name = "Đơn vị công tác")]
        public string DonVi { get; set; }

        [Display(Name = "Giờ NCKH đã quy đổi")]
        public double GioNghienCuuKhoaHoc { get; set; }

        // Quan hệ 1 cán bộ → nhiều đóng góp
        public ICollection<DongGopTacGia>? DanhSachDongGop { get; set; }
    }
}
