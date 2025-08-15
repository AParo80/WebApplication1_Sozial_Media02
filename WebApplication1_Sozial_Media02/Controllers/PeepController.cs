using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1_Sozial_Media02.Data;
using WebApplication1_Sozial_Media02.Models;

namespace WebApplication1_Sozial_Media02.Controllers
{
    public class PeepController : Controller
    {
        private readonly WebApplication1_Sozial_Media02Context _context;

        public PeepController(WebApplication1_Sozial_Media02Context context)
        {
            _context = context;
        }

        // GET: Peep
        public async Task<IActionResult> Index()
        {
            return View(await _context.Peep.ToListAsync());
        }

        // GET: Peep/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var peep = await _context.Peep
                .FirstOrDefaultAsync(m => m.ID == id);
            if (peep == null)
            {
                return NotFound();
            }

            return View(peep);
        }

        // GET: Peep/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Peep/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Term")] Peep peep)
        {
            if (ModelState.IsValid)
            {
                _context.Add(peep);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(peep);
        }

        // GET: Peep/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var peep = await _context.Peep.FindAsync(id);
            if (peep == null)
            {
                return NotFound();
            }
            return View(peep);
        }

        // POST: Peep/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Term")] Peep peep)
        {
            if (id != peep.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(peep);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PeepExists(peep.ID))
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
            return View(peep);
        }

        // GET: Peep/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var peep = await _context.Peep
                .FirstOrDefaultAsync(m => m.ID == id);
            if (peep == null)
            {
                return NotFound();
            }

            return View(peep);
        }

        // POST: Peep/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var peep = await _context.Peep.FindAsync(id);
            if (peep != null)
            {
                _context.Peep.Remove(peep);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PeepExists(int id)
        {
            return _context.Peep.Any(e => e.ID == id);
        }
    }
}
