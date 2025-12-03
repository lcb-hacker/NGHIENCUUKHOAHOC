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
    public class CongBoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CongBoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CongBo
        public async Task<IActionResult> Index()
        {
            var data = await _context.CongBo
                .Include(c => c.DanhSachTacGia)
                    .ThenInclude(d => d.CanBo)
                .ToListAsync();

            return View(data);
        }


        // GET: CongBo/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var congBo = await _context.CongBo
                .Include(c => c.DanhSachTacGia)
                    .ThenInclude(d => d.CanBo)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (congBo == null) return NotFound();

            return View(congBo);
        }


        // GET: CongBo/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CongBo/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TenCongBo,NamCongBo,LoaiTapChi,ChiSoKhoaHoc")] CongBo congBo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(congBo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(congBo);
        }

        // GET: CongBo/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var congBo = await _context.CongBo.FindAsync(id);
            if (congBo == null)
            {
                return NotFound();
            }
            return View(congBo);
        }

        // POST: CongBo/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenCongBo,NamCongBo,LoaiTapChi,ChiSoKhoaHoc")] CongBo congBo)
        {
            if (id != congBo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(congBo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CongBoExists(congBo.Id))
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
            return View(congBo);
        }

        // GET: CongBo/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var congBo = await _context.CongBo
                .FirstOrDefaultAsync(m => m.Id == id);
            if (congBo == null)
            {
                return NotFound();
            }

            return View(congBo);
        }

        // POST: CongBo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var congBo = await _context.CongBo.FindAsync(id);
            if (congBo != null)
            {
                _context.CongBo.Remove(congBo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CongBoExists(int id)
        {
            return _context.CongBo.Any(e => e.Id == id);
        }
    }
}
