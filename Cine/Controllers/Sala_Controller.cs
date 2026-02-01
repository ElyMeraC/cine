using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cine.Models;

namespace Cine.Controllers
{
    public class Sala_Controller : Controller
    {
        private readonly CiineDbcontext _context;

        public Sala_Controller(CiineDbcontext context)
        {
            _context = context;
        }

        // GET: Sala_
        public async Task<IActionResult> Index()
        {
            var ciineDbcontext = _context.Salas.Include(s => s.peliculaModel);
            return View(await ciineDbcontext.ToListAsync());
        }

        // GET: Sala_/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salaModel = await _context.Salas
                .Include(s => s.peliculaModel)
                .FirstOrDefaultAsync(m => m.id == id);
            if (salaModel == null)
            {
                return NotFound();
            }

            return View(salaModel);
        }

        // GET: Sala_/Create
        public IActionResult Create()
        {
            ViewData["PeliculaModelId"] = new SelectList(_context.Peliculas, "id", "Clasificacion");
            return View();
        }

        // POST: Sala_/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,Nombre,Capacidad,PeliculaModelId")] SalaModel salaModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(salaModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PeliculaModelId"] = new SelectList(_context.Peliculas, "id", "Clasificacion", salaModel.PeliculaModelId);
            return View(salaModel);
        }

        // GET: Sala_/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salaModel = await _context.Salas.FindAsync(id);
            if (salaModel == null)
            {
                return NotFound();
            }
            ViewData["PeliculaModelId"] = new SelectList(_context.Peliculas, "id", "Clasificacion", salaModel.PeliculaModelId);
            return View(salaModel);
        }

        // POST: Sala_/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,Nombre,Capacidad,PeliculaModelId")] SalaModel salaModel)
        {
            if (id != salaModel.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(salaModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SalaModelExists(salaModel.id))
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
            ViewData["PeliculaModelId"] = new SelectList(_context.Peliculas, "id", "Clasificacion", salaModel.PeliculaModelId);
            return View(salaModel);
        }

        // GET: Sala_/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salaModel = await _context.Salas
                .Include(s => s.peliculaModel)
                .FirstOrDefaultAsync(m => m.id == id);
            if (salaModel == null)
            {
                return NotFound();
            }

            return View(salaModel);
        }

        // POST: Sala_/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var salaModel = await _context.Salas.FindAsync(id);
            if (salaModel != null)
            {
                _context.Salas.Remove(salaModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SalaModelExists(int id)
        {
            return _context.Salas.Any(e => e.id == id);
        }
    }
}
