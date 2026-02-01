using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cine.Models
{
    public class FuncionController : Controller
    {
        private readonly CiineDbcontext _context;

        public FuncionController(CiineDbcontext context)
        {
            _context = context;
        }

        // GET: Funcion
        public async Task<IActionResult> Index()
        {
            var ciineDbcontext = _context.Funciones.Include(f => f.PeliculaModel);
            return View(await ciineDbcontext.ToListAsync());
        }

        // GET: Funcion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var funcionModel = await _context.Funciones
                .Include(f => f.PeliculaModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (funcionModel == null)
            {
                return NotFound();
            }

            return View(funcionModel);
        }

        // GET: Funcion/Create
        public IActionResult Create()
        {
            ViewData["PeliculaModelId"] = new SelectList(_context.Peliculas, "id", "Clasificacion");
            return View();
        }

        // POST: Funcion/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaHora,Hora,PeliculaModelId")] FuncionModel funcionModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(funcionModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PeliculaModelId"] = new SelectList(_context.Peliculas, "id", "Clasificacion", funcionModel.PeliculaModelId);
            return View(funcionModel);
        }

        // GET: Funcion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var funcionModel = await _context.Funciones.FindAsync(id);
            if (funcionModel == null)
            {
                return NotFound();
            }
            ViewData["PeliculaModelId"] = new SelectList(_context.Peliculas, "id", "Clasificacion", funcionModel.PeliculaModelId);
            return View(funcionModel);
        }

        // POST: Funcion/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaHora,Hora,PeliculaModelId")] FuncionModel funcionModel)
        {
            if (id != funcionModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(funcionModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FuncionModelExists(funcionModel.Id))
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
            ViewData["PeliculaModelId"] = new SelectList(_context.Peliculas, "id", "Clasificacion", funcionModel.PeliculaModelId);
            return View(funcionModel);
        }

        // GET: Funcion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var funcionModel = await _context.Funciones
                .Include(f => f.PeliculaModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (funcionModel == null)
            {
                return NotFound();
            }

            return View(funcionModel);
        }

        // POST: Funcion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var funcionModel = await _context.Funciones.FindAsync(id);
            if (funcionModel != null)
            {
                _context.Funciones.Remove(funcionModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FuncionModelExists(int id)
        {
            return _context.Funciones.Any(e => e.Id == id);
        }
    }
}
