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
    public class Pelicula_Controller : Controller
    {
        private readonly CiineDbcontext _context;

        public Pelicula_Controller(CiineDbcontext context)
        {
            _context = context;
        }

        // GET: Pelicula_
        public async Task<IActionResult> Index()
        {
            return View(await _context.Peliculas.ToListAsync());
        }

        // GET: Pelicula_/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var peliculaModel = await _context.Peliculas
                .FirstOrDefaultAsync(m => m.id == id);
            if (peliculaModel == null)
            {
                return NotFound();
            }

            return View(peliculaModel);
        }

        // GET: Pelicula_/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Pelicula_/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,Titulo,Genero,Duracion,Clasificacion,Idioma,PosterUrl")] PeliculaModel peliculaModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(peliculaModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(peliculaModel);
        }

        // GET: Pelicula_/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var peliculaModel = await _context.Peliculas.FindAsync(id);
            if (peliculaModel == null)
            {
                return NotFound();
            }
            return View(peliculaModel);
        }

        // POST: Pelicula_/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,Titulo,Genero,Duracion,Clasificacion,Idioma,PosterUrl")] PeliculaModel peliculaModel)
        {
            if (id != peliculaModel.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(peliculaModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PeliculaModelExists(peliculaModel.id))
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
            return View(peliculaModel);
        }

        // GET: Pelicula_/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var peliculaModel = await _context.Peliculas
                .FirstOrDefaultAsync(m => m.id == id);
            if (peliculaModel == null)
            {
                return NotFound();
            }

            return View(peliculaModel);
        }

        // POST: Pelicula_/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var peliculaModel = await _context.Peliculas.FindAsync(id);
            if (peliculaModel != null)
            {
                _context.Peliculas.Remove(peliculaModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PeliculaModelExists(int id)
        {
            return _context.Peliculas.Any(e => e.id == id);
        }
    }
}
