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
    public class IngredientesController : Controller
    {
        private readonly RecetasDbContext _context;

        public IngredientesController(RecetasDbContext context)
        {
            _context = context;
        }

        // GET: Ingredientes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Ingredientes.ToListAsync());
        }

        
        public JsonResult ListaIngredientes()
        {
            return Json(_context.Ingredientes.ToList());
        }



        // GET: Ingredientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredientesModel = await _context.Ingredientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ingredientesModel == null)
            {
                return NotFound();
            }

            return View(ingredientesModel);
        }

        // GET: Ingredientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ingredientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Cantidad,Unidad,Calorias,Id,isDelete")] IngredientesModel ingredientesModel)
        {
            ingredientesModel.Create_At = DateTime.Now;
            ingredientesModel.Update_At = DateTime.Now;

            if (ModelState.IsValid)
            {
                _context.Add(ingredientesModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ingredientesModel);
        }

        // GET: Ingredientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredientesModel = await _context.Ingredientes.FindAsync(id);
            if (ingredientesModel == null)
            {
                return NotFound();
            }
            return View(ingredientesModel);
        }

        // POST: Ingredientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Nombre,Cantidad,Unidad,Calorias,Id,Create_At,Update_At,isDelete")] IngredientesModel ingredientesModel)
        {
            if (id != ingredientesModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ingredientesModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IngredientesModelExists(ingredientesModel.Id))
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
            return View(ingredientesModel);
        }

        // GET: Ingredientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredientesModel = await _context.Ingredientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ingredientesModel == null)
            {
                return NotFound();
            }

            return View(ingredientesModel);
        }

        // POST: Ingredientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ingredientesModel = await _context.Ingredientes.FindAsync(id);
            if (ingredientesModel != null)
            {
                _context.Ingredientes.Remove(ingredientesModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IngredientesModelExists(int id)
        {
            return _context.Ingredientes.Any(e => e.Id == id);
        }
    }
}
