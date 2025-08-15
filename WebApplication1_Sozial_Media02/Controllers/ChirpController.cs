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
    public class ChirpController : Controller
    {
        private readonly WebApplication1_Sozial_Media02Context _context;

        public ChirpController(WebApplication1_Sozial_Media02Context context)
        {
            _context = context;
        }

        // GET: Chirp
        public async Task<IActionResult> Index()
        {
            var webApplication1_Sozial_Media02Context = _context.Chirp.Include(c => c.User);
            return View(await webApplication1_Sozial_Media02Context.ToListAsync());
        }

        public async Task<IActionResult> UserChirpIndex(List<Chirp> userChirps)
        {
            // Listet alle User Chirps auf!
            return View(userChirps);
        }

        // GET: Chirp/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chirp = await _context.Chirp
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (chirp == null)
            {
                return NotFound();
            }

            return View(chirp);
        }

        // GET: Chirp/Create
        public IActionResult Create()
        {
            ViewData["UserID"] = new SelectList(_context.User, "Id", "Password");
            return View();
        }

        // POST: Chirp/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Content")] Chirp chirp)
        {
            User user = UserFinden();
            chirp.User = user;
            chirp.UserID = user.Id;

            if (chirp.User == null)
            {
                string fehlermeldung = "User anhand des Cookies NICHT gefunden!";
                return RedirectToAction("Fehler", "User", new { fehlermeldung });
            }   

            if(chirp.Content.Length > 123)
            {
                string fehlermeldung = "Der eingegebene Text ist zu lange!!!";
                return RedirectToAction("Fehler", "User", new { fehlermeldung });
            }

            if (ModelState.IsValid)
            {
                _context.Add(chirp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserID"] = new SelectList(_context.User, "Id", "Password", chirp.UserID);
            return View(chirp);
        }

        // GET: Chirp/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chirp = await _context.Chirp.FindAsync(id);
            if (chirp == null)
            {
                return NotFound();
            }
            ViewData["UserID"] = new SelectList(_context.User, "Id", "Password", chirp.UserID);
            return View(chirp);
        }

        // POST: Chirp/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Content,UserID,CPostingDate")] Chirp chirp)
        {
            if (id != chirp.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chirp);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChirpExists(chirp.ID))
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
            ViewData["UserID"] = new SelectList(_context.User, "Id", "Password", chirp.UserID);
            return View(chirp);
        }

        // GET: Chirp/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chirp = await _context.Chirp
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (chirp == null)
            {
                return NotFound();
            }

            return View(chirp);
        }

        // POST: Chirp/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chirp = await _context.Chirp.FindAsync(id);
            if (chirp != null)
            {
                _context.Chirp.Remove(chirp);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChirpExists(int id)
        {
            return _context.Chirp.Any(e => e.ID == id);
        }

        //---------------------------------------------------------
        public User UserFinden()
        {
            // wenn User NICHt gefunden wird anhand seines Cookies --> user = null

            string guid = Request.Cookies["guid"].ToString();
            User user = _context.User.Where(x => x.Guid == guid).FirstOrDefault();
            
            if (user == null)
            {
                //string fehlermeldung = "User anhand des Cookies NICHT gefunden!";
                //return RedirectToAction("Fehler", "User", new { fehlermeldung });
                return null;
            }
            else
            {
                return user;
            }
        }
    }
}
