using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NGHIENCUUKHOAHOC.Data;
using NGHIENCUUKHOAHOC.Models;

namespace NGHIENCUUKHOAHOC.Controllers
{
    public class GiaoTrinhController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GiaoTrinhController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: GiaoTrinh

        public async Task<IActionResult> Index()
        {
            var giaoTrinh = await _context.GiaoTrinh
                .Include(g => g.DanhSachTacGia)
                    .ThenInclude(d => d.CanBo)
                .ToListAsync();

            return View(giaoTrinh);
        }


        // GET: GiaoTrinh/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var giaoTrinh = await _context.GiaoTrinh
                .Include(g => g.DanhSachTacGia)
                    .ThenInclude(t => t.CanBo)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (giaoTrinh == null) return NotFound();

            return View(giaoTrinh);
        }


        // GET: GiaoTrinh/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: GiaoTrinh/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TenGiaoTrinh,LoaiTaiLieu,NamBienSoan,TinhTrangXuatBan")] GiaoTrinh giaoTrinh)
        {
            if (ModelState.IsValid)
            {
                _context.Add(giaoTrinh);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(giaoTrinh);
        }

        // GET: GiaoTrinh/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var giaoTrinh = await _context.GiaoTrinh.FindAsync(id);
            if (giaoTrinh == null)
            {
                return NotFound();
            }
            return View(giaoTrinh);
        }

        // POST: GiaoTrinh/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenGiaoTrinh,LoaiTaiLieu,NamBienSoan,TinhTrangXuatBan")] GiaoTrinh giaoTrinh)
        {
            if (id != giaoTrinh.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(giaoTrinh);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GiaoTrinhExists(giaoTrinh.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(giaoTrinh);
        }

        // GET: GiaoTrinh/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var giaoTrinh = await _context.GiaoTrinh
                .FirstOrDefaultAsync(m => m.Id == id);
            if (giaoTrinh == null)
            {
                return NotFound();
            }

            return View(giaoTrinh);
        }

        // POST: GiaoTrinh/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var giaoTrinh = await _context.GiaoTrinh.FindAsync(id);
            if (giaoTrinh != null)
            {
                _context.GiaoTrinh.Remove(giaoTrinh);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GiaoTrinhExists(int id)
        {
            return _context.GiaoTrinh.Any(e => e.Id == id);
        }
    }
}
