using System.ComponentModel.DataAnnotations;

namespace NGHIENCUUKHOAHOC.Models
{
    public class TienDoBienSoan
    {
        public int Id { get; set; }

        [Display(Name = "Giáo trình")]
        public int GiaoTrinhId { get; set; }
        public GiaoTrinh GiaoTrinh { get; set; }

        [Display(Name = "Ngày cập nhật")]
        [DataType(DataType.Date)]
        public DateTime NgayCapNhat { get; set; }

        [Display(Name = "Mốc tiến độ")]
        public string MocTienDo { get; set; }

        [Display(Name = "% hoàn thành")]
        public int PhanTramHoanThanh { get; set; }

        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }
    }
}
