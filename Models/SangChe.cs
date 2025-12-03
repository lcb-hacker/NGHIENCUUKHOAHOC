using System.ComponentModel.DataAnnotations;

namespace NGHIENCUUKHOAHOC.Models
{
    public class SangChe
    {
        public int Id { get; set; }

        [Display(Name = "Tên văn bằng / sáng chế")]
        public string TenSangChe { get; set; }

        [Display(Name = "Mã số sáng chế")]
        public string MaSo { get; set; }

        [Display(Name = "Ngày cấp")]
        [DataType(DataType.Date)]
        public DateTime NgayCap { get; set; }

        [Display(Name = "Phạm vi bảo hộ")]
        public string PhamViBaoHo { get; set; }

        public ICollection<DongGopTacGia>? DanhSachTacGia { get; set; }
    }
}
