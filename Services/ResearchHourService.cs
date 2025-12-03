using Microsoft.EntityFrameworkCore;
using NGHIENCUUKHOAHOC.Data;
using NGHIENCUUKHOAHOC.Models.DTO;

namespace NGHIENCUUKHOAHOC.Services
{
    public class ResearchHourService
    {
        private readonly ApplicationDbContext _context;

        public ResearchHourService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Tính giờ cho Công bố khoa học
        public async Task<List<GioTacGiaVM>> TinhGioChoCongBo(int congBoId, double gioQuyDoi)
        {
            var congBo = await _context.CongBo
                .Include(c => c.DanhSachTacGia)
                    .ThenInclude(d => d.CanBo)
                .FirstOrDefaultAsync(c => c.Id == congBoId);

            if (congBo == null)
                return new List<GioTacGiaVM>();

            var gioTheoTacGia = congBo.DanhSachTacGia
                .Select(d => new GioTacGiaVM
                {
                    CanBoId = d.CanBoId,
                    HoTen = d.CanBo?.HoTen ?? "(Không có tên)",
                    GioDuocTinh = (d.TyLeDongGop / 100.0) * gioQuyDoi
                })
                .ToList();

            return gioTheoTacGia;
        }
    }
}
