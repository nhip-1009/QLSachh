using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSachh.Models;
using QLSachh.Models;

namespace QLSachh.Controllers
{
    public class ThamsoController : Controller
    {
        private readonly QLThuVienContext _context;

        public ThamsoController(QLThuVienContext context)
        {
            _context = context;
        }

        // GET: Thamso
        public async Task<IActionResult> Index()
        {
            return View(await _context.Thamsos.ToListAsync());
        }

        // GET: Thamso/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thamso = await _context.Thamsos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (thamso == null)
            {
                return NotFound();
            }

            return View(thamso);
        }

        // GET: Thamso/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Thamso/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TuoiToiDa,TuoiToiThieu,ThoiHanThe,ThoiHanNhanSach,SoSachMuonToiDa,SoNgayMuonToiDa,DonGiaPhat,AdQdkiemTraSoTienThu")] Thamso thamso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(thamso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(thamso);
        }

        // GET: Thamso/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thamso = await _context.Thamsos.FindAsync(id);
            if (thamso == null)
            {
                return NotFound();
            }
            return View(thamso);
        }

        // POST: Thamso/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TuoiToiDa,TuoiToiThieu,ThoiHanThe,ThoiHanNhanSach,SoSachMuonToiDa,SoNgayMuonToiDa,DonGiaPhat,AdQdkiemTraSoTienThu")] Thamso thamso)
        {
            if (id != thamso.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(thamso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ThamsoExists(thamso.Id))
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
            return View(thamso);
        }

        // GET: Thamso/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thamso = await _context.Thamsos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (thamso == null)
            {
                return NotFound();
            }

            return View(thamso);
        }

        // POST: Thamso/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var thamso = await _context.Thamsos.FindAsync(id);
            if (thamso != null)
            {
                _context.Thamsos.Remove(thamso);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ThamsoExists(int id)
        {
            return _context.Thamsos.Any(e => e.Id == id);
        }
    }
}
