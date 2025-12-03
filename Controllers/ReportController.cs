using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGHIENCUUKHOAHOC.Data;

namespace NGHIENCUUKHOAHOC.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Trang báo cáo tổng quan
        public IActionResult Index()
        {
            return View();
        }

        // =====================================================
        // API 1: Số công bố theo năm
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> PublicationsPerYear()
        {
            var data = await _context.CongBo
                .GroupBy(cb => cb.NamCongBo)
                .Select(g => new
                {
                    Nam = g.Key,
                    SoLuong = g.Count()
                })
                .OrderBy(x => x.Nam)
                .ToListAsync();

            return Json(data);
        }

        // =====================================================
        // API 2: Giờ NCKH theo giảng viên
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> HoursPerStaff()
        {
            // Mỗi giảng viên có tổng giờ NCKH = sum theo đóng góp
            var data = await _context.CanBo
                .Select(cb => new
                {
                    TenGiangVien = cb.HoTen,
                    GioNCKH = _context.DongGopTacGia
                        .Where(d => d.CanBoId == cb.Id)
                        .Sum(d => (double?)(d.TyLeDongGop)) ?? 0
                })
                .ToListAsync();

            return Json(data);
        }
    }
}
