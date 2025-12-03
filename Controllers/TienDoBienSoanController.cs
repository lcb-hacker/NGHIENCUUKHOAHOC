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
    public class TienDoBienSoanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TienDoBienSoanController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TienDoGiaoTrinh
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.TienDoBienSoan.Include(t => t.GiaoTrinh);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: TienDoGiaoTrinh/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tienDoGiaoTrinh = await _context.TienDoBienSoan
                .Include(t => t.GiaoTrinh)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tienDoGiaoTrinh == null)
            {
                return NotFound();
            }

            return View(tienDoGiaoTrinh);
        }

        // GET: TienDoGiaoTrinh/Create
        public IActionResult Create()
        {
            ViewData["GiaoTrinhId"] = new SelectList(_context.GiaoTrinh, "Id", "TenGiaoTrinh");
            return View();
        }

        // POST: TienDoGiaoTrinh/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,GiaoTrinhId,NgayCapNhat,MocTienDo,PhanTramHoanThanh,GhiChu")] TienDoBienSoan tienDoGiaoTrinh)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tienDoGiaoTrinh);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GiaoTrinhId"] = new SelectList(_context.GiaoTrinh, "Id", "TenGiaoTrinh", tienDoGiaoTrinh.GiaoTrinhId);
            return View(tienDoGiaoTrinh);
        }

        // GET: TienDoGiaoTrinh/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.TienDoBienSoan.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            ViewData["GiaoTrinhId"] = new SelectList(_context.GiaoTrinh, "Id", "TenGiaoTrinh", item.GiaoTrinhId);

            return View(item);
        }


        // POST: TienDoGiaoTrinh/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,GiaoTrinhId,NgayCapNhat,MocTienDo,PhanTramHoanThanh,GhiChu")] TienDoBienSoan tienDoGiaoTrinh)
        {
            if (id != tienDoGiaoTrinh.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tienDoGiaoTrinh);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TienDoGiaoTrinhExists(tienDoGiaoTrinh.Id))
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
            ViewData["GiaoTrinhId"] = new SelectList(_context.GiaoTrinh, "Id", "TenGiaoTrinh", tienDoGiaoTrinh.GiaoTrinhId);
            return View(tienDoGiaoTrinh);
        }

        // GET: TienDoGiaoTrinh/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tienDoGiaoTrinh = await _context.TienDoBienSoan
                .Include(t => t.GiaoTrinh)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tienDoGiaoTrinh == null)
            {
                return NotFound();
            }

            return View(tienDoGiaoTrinh);
        }

        // POST: TienDoGiaoTrinh/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tienDoGiaoTrinh = await _context.TienDoBienSoan.FindAsync(id);
            if (tienDoGiaoTrinh != null)
            {
                _context.TienDoBienSoan.Remove(tienDoGiaoTrinh);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TienDoGiaoTrinhExists(int id)
        {
            return _context.TienDoBienSoan.Any(e => e.Id == id);
        }
    }
}
