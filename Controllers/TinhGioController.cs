using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGHIENCUUKHOAHOC.Data;
using NGHIENCUUKHOAHOC.Services;

namespace NGHIENCUUKHOAHOC.Controllers
{
    public class TinhGioController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly DichVuTinhGioNCKH _service;

        public TinhGioController(ApplicationDbContext context)
        {
            _context = context;
            _service = new DichVuTinhGioNCKH(context);
        }

        // Trang chọn giảng viên
        public async Task<IActionResult> Index()
        {
            ViewBag.CanBo = await _context.CanBo.ToListAsync();
            return View();
        }

        // Trang chi tiết giờ
        public async Task<IActionResult> ChiTiet(int id)
        {
            var canBo = await _context.CanBo.FindAsync(id);
            if (canBo == null) return NotFound();

            ViewBag.CanBo = canBo;
            ViewBag.TongGio = await _service.TinhTongGioChoCanBo(id);

            var chiTiet = await _service.ChiTiet(id);
            return View(chiTiet);
        }
    }
}
