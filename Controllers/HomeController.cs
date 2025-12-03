using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NGHIENCUUKHOAHOC.Data;
using NGHIENCUUKHOAHOC.Models;
using NGHIENCUUKHOAHOC.Services;

namespace NGHIENCUUKHOAHOC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly DichVuTinhGioNCKH _service;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
            _service = new DichVuTinhGioNCKH(context);
        }

        // ------------------------------
        // DASHBOARD T?NG QUAN
        // ------------------------------
        public async Task<IActionResult> Index()
        {
            var vm = new DashboardVM
            {
                TongCanBo = await _context.CanBo.CountAsync(),
                TongGiaoTrinh = await _context.GiaoTrinh.CountAsync(),
                TongCongBo = await _context.CongBo.CountAsync(),
                TongSangChe = await _context.SangChe.CountAsync(),
                TongGioNCKH = await TinhTongGio()
            };

            return View(vm);
        }

        private async Task<double> TinhTongGio()
        {
            double total = 0;
            var dsCanBo = await _context.CanBo.ToListAsync();

            foreach (var cb in dsCanBo)
            {
                total += await _service.TinhTongGioChoCanBo(cb.Id);
            }

            return total;
        }

        // M?c ??nh
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
