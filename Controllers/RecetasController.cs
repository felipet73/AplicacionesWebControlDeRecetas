using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AplicacionesWebControlDeRecetas.Data;
using AplicacionesWebControlDeRecetas.Models.Entidades;

namespace AplicacionesWebControlDeRecetas.Controllers
{
    public class RecetasController : Controller
    {
        private readonly RecetasDbContext _context;

        public RecetasController(RecetasDbContext context)
        {
            _context = context;
        }

        // GET: Recetas
        public async Task<IActionResult> Index()
        {
            var recetasDbContext = _context.Recetas.Include(r => r.IngredientesModel);
            return View(await recetasDbContext.ToListAsync());
        }

        // GET: Recetas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recetasModel = await _context.Recetas
                .Include(r => r.IngredientesModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (recetasModel == null)
            {
                return NotFound();
            }

            return View(recetasModel);
        }

        // GET: Recetas/Create
        public IActionResult Create()
        {
            ViewData["IngredientesModelId"] = new SelectList(_context.Ingredientes, "Id", "Nombre");
            return View();
        }

        // POST: Recetas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IngredientesModelId,Nombre,Descripcion,TiempoPreparacion,Dificultad,Id,Create_At,Update_At,isDelete")] RecetasModel recetasModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(recetasModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IngredientesModelId"] = new SelectList(_context.Ingredientes, "Id", "Nombre", recetasModel.IngredientesModelId);
            return View(recetasModel);
        }

        // GET: Recetas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recetasModel = await _context.Recetas.FindAsync(id);
            if (recetasModel == null)
            {
                return NotFound();
            }
            ViewData["IngredientesModelId"] = new SelectList(_context.Ingredientes, "Id", "Nombre", recetasModel.IngredientesModelId);
            return View(recetasModel);
        }

        // POST: Recetas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IngredientesModelId,Nombre,Descripcion,TiempoPreparacion,Dificultad,Id,Create_At,Update_At,isDelete")] RecetasModel recetasModel)
        {
            if (id != recetasModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recetasModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecetasModelExists(recetasModel.Id))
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
            ViewData["IngredientesModelId"] = new SelectList(_context.Ingredientes, "Id", "Nombre", recetasModel.IngredientesModelId);
            return View(recetasModel);
        }

        // GET: Recetas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recetasModel = await _context.Recetas
                .Include(r => r.IngredientesModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (recetasModel == null)
            {
                return NotFound();
            }

            return View(recetasModel);
        }

        // POST: Recetas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recetasModel = await _context.Recetas.FindAsync(id);
            if (recetasModel != null)
            {
                _context.Recetas.Remove(recetasModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecetasModelExists(int id)
        {
            return _context.Recetas.Any(e => e.Id == id);
        }
    }
}
