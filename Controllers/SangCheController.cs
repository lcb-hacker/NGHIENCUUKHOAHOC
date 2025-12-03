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
    public class SangCheController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SangCheController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SangChes
        public async Task<IActionResult> Index()
        {
            var sangChe = await _context.SangChe
                .Include(s => s.DanhSachTacGia)
                    .ThenInclude(d => d.CanBo)
                .ToListAsync();

            return View(sangChe);
        }


        // GET: SangChes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sangChe = await _context.SangChe
                .Include(s => s.DanhSachTacGia)
                    .ThenInclude(t => t.CanBo)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sangChe == null) return NotFound();

            return View(sangChe);
        }


        // GET: SangChes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SangChes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TenSangChe,MaSo,NgayCap,PhamViBaoHo")] SangChe sangChe)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sangChe);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sangChe);
        }

        // GET: SangChes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sangChe = await _context.SangChe.FindAsync(id);
            if (sangChe == null)
            {
                return NotFound();
            }
            return View(sangChe);
        }

        // POST: SangChes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenSangChe,MaSo,NgayCap,PhamViBaoHo")] SangChe sangChe)
        {
            if (id != sangChe.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sangChe);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SangCheExists(sangChe.Id))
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
            return View(sangChe);
        }

        // GET: SangChes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sangChe = await _context.SangChe
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sangChe == null)
            {
                return NotFound();
            }

            return View(sangChe);
        }

        // POST: SangChes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sangChe = await _context.SangChe.FindAsync(id);
            if (sangChe != null)
            {
                _context.SangChe.Remove(sangChe);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SangCheExists(int id)
        {
            return _context.SangChe.Any(e => e.Id == id);
        }
    }
}
