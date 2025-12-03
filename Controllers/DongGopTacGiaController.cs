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
    public class DongGopTacGiaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DongGopTacGiaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DongGopTacGia
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.DongGopTacGia.Include(d => d.CanBo).Include(d => d.CongBo).Include(d => d.GiaoTrinh).Include(d => d.SangChe);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: DongGopTacGia/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dongGopTacGia = await _context.DongGopTacGia
                .Include(d => d.CanBo)
                .Include(d => d.CongBo)
                .Include(d => d.GiaoTrinh)
                .Include(d => d.SangChe)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (dongGopTacGia == null)
            {
                return NotFound();
            }

            return View(dongGopTacGia);
        }

        // GET: DongGopTacGia/Create
        public IActionResult Create()
        {
            ViewData["CanBoId"] = new SelectList(_context.CanBo, "Id", "HoTen");
            ViewData["GiaoTrinhId"] = new SelectList(_context.GiaoTrinh, "Id", "TenGiaoTrinh");
            ViewData["CongBoId"] = new SelectList(_context.CongBo, "Id", "TenCongBo");
            ViewData["SangCheId"] = new SelectList(_context.SangChe, "Id", "TenSangChe");

            return View();
        }

        // POST: DongGopTacGia/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CanBoId,GiaoTrinhId,CongBoId,SangCheId,TyLeDongGop,VaiTro")] DongGopTacGia dongGopTacGia)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dongGopTacGia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CanBoId"] = new SelectList(_context.CanBo, "Id", "HoTen", dongGopTacGia.CanBoId);
            ViewData["CongBoId"] = new SelectList(_context.CongBo, "Id", "TenCongBo", dongGopTacGia.CongBoId);
            ViewData["GiaoTrinhId"] = new SelectList(_context.GiaoTrinh, "Id", "TenGiaoTrinh", dongGopTacGia.GiaoTrinhId);
            ViewData["SangCheId"] = new SelectList(_context.SangChe, "Id", "Id", dongGopTacGia.SangCheId);
            return View(dongGopTacGia);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var item = await _context.DongGopTacGia.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            ViewData["CanBoId"] = new SelectList(_context.CanBo, "Id", "HoTen", item.CanBoId);
            ViewData["GiaoTrinhId"] = new SelectList(_context.GiaoTrinh, "Id", "TenGiaoTrinh", item.GiaoTrinhId);
            ViewData["CongBoId"] = new SelectList(_context.CongBo, "Id", "TenCongBo", item.CongBoId);
            ViewData["SangCheId"] = new SelectList(_context.SangChe, "Id", "TenSangChe", item.SangCheId);

            return View(item);
        }


        // POST: DongGopTacGia/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CanBoId,GiaoTrinhId,CongBoId,SangCheId,TyLeDongGop,VaiTro")] DongGopTacGia dongGopTacGia)
        {
            if (id != dongGopTacGia.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dongGopTacGia);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DongGopTacGiaExists(dongGopTacGia.Id))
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
            ViewData["CanBoId"] = new SelectList(_context.CanBo, "Id", "HoTen", dongGopTacGia.CanBoId);
            ViewData["CongBoId"] = new SelectList(_context.CongBo, "Id", "TenCongBo", dongGopTacGia.CongBoId);
            ViewData["GiaoTrinhId"] = new SelectList(_context.GiaoTrinh, "Id", "TenGiaoTrinh", dongGopTacGia.GiaoTrinhId);
            ViewData["SangCheId"] = new SelectList(_context.SangChe, "Id", "TenSangChe", dongGopTacGia.SangCheId);
            return View(dongGopTacGia);
        }

        // GET: DongGopTacGia/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dongGopTacGia = await _context.DongGopTacGia
                .Include(d => d.CanBo)
                .Include(d => d.CongBo)
                .Include(d => d.GiaoTrinh)
                .Include(d => d.SangChe)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (dongGopTacGia == null)
            {
                return NotFound();
            }

            return View(dongGopTacGia);
        }

        // POST: DongGopTacGia/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dongGopTacGia = await _context.DongGopTacGia.FindAsync(id);
            if (dongGopTacGia != null)
            {
                _context.DongGopTacGia.Remove(dongGopTacGia);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DongGopTacGiaExists(int id)
        {
            return _context.DongGopTacGia.Any(e => e.Id == id);
        }
    }
}
