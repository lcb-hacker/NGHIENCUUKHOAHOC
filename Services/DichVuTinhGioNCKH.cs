using Microsoft.EntityFrameworkCore;
using NGHIENCUUKHOAHOC.Data;
using NGHIENCUUKHOAHOC.Models;

namespace NGHIENCUUKHOAHOC.Services
{
    public class DichVuTinhGioNCKH
    {
        private readonly ApplicationDbContext _context;

        public DichVuTinhGioNCKH(ApplicationDbContext context)
        {
            _context = context;
        }

        // Giờ quy đổi mẫu (bạn tùy chỉnh)
        private const double GIO_CONG_BO = 10;
        private const double GIO_GIAO_TRINH = 20;
        private const double GIO_SANG_CHE = 30;

        // ================================================================
        // 1) Tính giờ NCKH cho 1 cán bộ
        // ================================================================
        public async Task<double> TinhTongGioChoCanBo(int canBoId)
        {
            double total = 0;

            // 1. Giờ từ Công bố khoa học
            var congBo = await _context.DongGopTacGia
                .Include(d => d.CongBo)
                .Where(d => d.CanBoId == canBoId && d.CongBoId != null)
                .ToListAsync();

            foreach (var item in congBo)
            {
                total += GIO_CONG_BO * item.TyLeDongGop / 100.0;
            }

            // 2. Giờ từ Sáng chế
            var sangChe = await _context.DongGopTacGia
                .Include(d => d.SangChe)
                .Where(d => d.CanBoId == canBoId && d.SangCheId != null)
                .ToListAsync();

            foreach (var item in sangChe)
            {
                total += GIO_SANG_CHE * item.TyLeDongGop / 100.0;
            }

            // 3. Giờ từ Giáo trình (CHỈ tính khi tiến độ = 100%)
            var giaoTrinh = await _context.DongGopTacGia
                .Include(d => d.GiaoTrinh)
                    .ThenInclude(g => g.TienDoBienSoan)
                .Where(d => d.CanBoId == canBoId && d.GiaoTrinhId != null)
                .ToListAsync();

            foreach (var item in giaoTrinh)
            {
                bool hoanThanh = item.GiaoTrinh.TienDoBienSoan
                                    .Any(t => t.PhanTramHoanThanh == 100);

                if (hoanThanh)
                    total += GIO_GIAO_TRINH * item.TyLeDongGop / 100.0;
            }

            return total;
        }


        // ================================================================
        // 2) Trả về danh sách chi tiết theo từng loại công trình
        // ================================================================
        public async Task<List<ChiTietGioNCKH>> ChiTiet(int canBoId)
        {
            var ketQua = new List<ChiTietGioNCKH>();

            // Công bố
            var congBo = await _context.DongGopTacGia
                .Include(d => d.CongBo)
                .Where(d => d.CanBoId == canBoId && d.CongBoId != null)
                .ToListAsync();

            foreach (var item in congBo)
            {
                ketQua.Add(new ChiTietGioNCKH
                {
                    TenCongTrinh = item.CongBo.TenCongBo,
                    Loai = "Công bố khoa học",
                    Gio = GIO_CONG_BO * item.TyLeDongGop / 100
                });
            }

            // Sáng chế
            var sangChe = await _context.DongGopTacGia
                .Include(d => d.SangChe)
                .Where(d => d.CanBoId == canBoId && d.SangCheId != null)
                .ToListAsync();

            foreach (var item in sangChe)
            {
                ketQua.Add(new ChiTietGioNCKH
                {
                    TenCongTrinh = item.SangChe.TenSangChe,
                    Loai = "Sáng chế",
                    Gio = GIO_SANG_CHE * item.TyLeDongGop / 100
                });
            }

            // Giáo trình (chỉ tính khi 100%)
            var giaoTrinh = await _context.DongGopTacGia
                .Include(d => d.GiaoTrinh)
                    .ThenInclude(g => g.TienDoBienSoan)
                .Where(d => d.CanBoId == canBoId && d.GiaoTrinhId != null)
                .ToListAsync();

            foreach (var item in giaoTrinh)
            {
                bool hoanThanh = item.GiaoTrinh.TienDoBienSoan
                                    .Any(t => t.PhanTramHoanThanh == 100);

                if (hoanThanh)
                {
                    ketQua.Add(new ChiTietGioNCKH
                    {
                        TenCongTrinh = item.GiaoTrinh.TenGiaoTrinh,
                        Loai = "Giáo trình",
                        Gio = GIO_GIAO_TRINH * item.TyLeDongGop / 100
                    });
                }
            }

            return ketQua;
        }
    }


    // Model hiển thị chi tiết
    public class ChiTietGioNCKH
    {
        public string TenCongTrinh { get; set; }
        public string Loai { get; set; }
        public double Gio { get; set; }
    }
}
