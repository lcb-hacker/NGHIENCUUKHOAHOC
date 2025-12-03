using System.ComponentModel.DataAnnotations;

namespace NGHIENCUUKHOAHOC.Models
{
    public class DongGopTacGia
    {
        public int Id { get; set; }

        // ----------- CÁN BỘ -----------
        [Display(Name = "Cán bộ / giảng viên")]
        public int CanBoId { get; set; }
        public CanBo CanBo { get; set; }

        // ----------- GIÁO TRÌNH -----------
        public int? GiaoTrinhId { get; set; }
        public GiaoTrinh? GiaoTrinh { get; set; }

        // ----------- CÔNG BỐ -----------
        public int? CongBoId { get; set; }
        public CongBo? CongBo { get; set; }

        // ----------- SÁNG CHẾ -----------
        public int? SangCheId { get; set; }
        public SangChe? SangChe { get; set; }

        // ----------- TỶ LỆ -----------
        [Display(Name = "Tỷ lệ đóng góp (%)")]
        public double TyLeDongGop { get; set; }

        [Display(Name = "Vai trò tác giả")]
        public string VaiTro { get; set; }
    }
}
