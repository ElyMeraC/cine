using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cine.Models
{
    public class AdministradorController : Controller
    {
        private readonly CiineDbcontext _context;

        public AdministradorController(CiineDbcontext context)
        {
            _context = context;
        }

        // GET: Administrador
        public async Task<IActionResult> Index()
        {
            return View(await _context.AdministradorModel.ToListAsync());
        }

        // GET: Administrador/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var administradorModel = await _context.AdministradorModel
                .FirstOrDefaultAsync(m => m.id == id);
            if (administradorModel == null)
            {
                return NotFound();
            }

            return View(administradorModel);
        }

        // GET: Administrador/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Administrador/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,Nombre,Apellido,Telefono,Correo,Contrasena")] AdministradorModel administradorModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(administradorModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(administradorModel);
        }

        // GET: Administrador/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var administradorModel = await _context.AdministradorModel.FindAsync(id);
            if (administradorModel == null)
            {
                return NotFound();
            }
            return View(administradorModel);
        }

        // POST: Administrador/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,Nombre,Apellido,Telefono,Correo,Contrasena")] AdministradorModel administradorModel)
        {
            if (id != administradorModel.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(administradorModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdministradorModelExists(administradorModel.id))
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
            return View(administradorModel);
        }

        // GET: Administrador/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var administradorModel = await _context.AdministradorModel
                .FirstOrDefaultAsync(m => m.id == id);
            if (administradorModel == null)
            {
                return NotFound();
            }

            return View(administradorModel);
        }

        // POST: Administrador/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var administradorModel = await _context.AdministradorModel.FindAsync(id);
            if (administradorModel != null)
            {
                _context.AdministradorModel.Remove(administradorModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdministradorModelExists(int id)
        {
            return _context.AdministradorModel.Any(e => e.id == id);
        }
    }
}
