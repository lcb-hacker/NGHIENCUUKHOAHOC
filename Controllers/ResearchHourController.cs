using Microsoft.AspNetCore.Mvc;
using NGHIENCUUKHOAHOC.Data;
using NGHIENCUUKHOAHOC.Services;
using NGHIENCUUKHOAHOC.Models.DTO;

namespace NGHIENCUUKHOAHOC.Controllers
{
    public class ResearchHourController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ResearchHourService _service;

        public ResearchHourController(ApplicationDbContext context)
        {
            _context = context;
            _service = new ResearchHourService(context);
        }

        public async Task<IActionResult> GioCongBo(int id)
        {
            // Giờ quy đổi (bạn có thể lấy từ database)
            double gioQuyDoi = 10;

            List<GioTacGiaVM> gio = await _service.TinhGioChoCongBo(id, gioQuyDoi);

            return View(gio);
        }
    }
}
