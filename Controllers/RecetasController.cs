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
            return View(await _context.Recetas.ToListAsync());
        }

        // GET: Recetas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recetasModel = await _context.Recetas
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
            return View();
        }

        // POST: Recetas/AgregarReceta
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<JsonResult> AgregarReceta(RecetasModel recetasModel)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (recetasModel == null)
                    return Json(new { success = false, message = "Receta no puede ser nula." });
                if (recetasModel.Nombre == null || recetasModel.Nombre.Trim() == "")
                    return Json(new { success = false, message = "El nombre de la receta es obligatorio." });
                if (recetasModel.Descripcion == null || recetasModel.Descripcion.Trim() == "")
                    return Json(new { success = false, message = "La descripción de la receta es obligatoria." });
                if (recetasModel.TiempoPreparacion <= 0)
                    return Json(new { success = false, message = "El tiempo de preparación debe ser mayor a cero." });
                if (recetasModel.Dificultad == null || recetasModel.Dificultad.Trim() == "")
                    return Json(new { success = false, message = "La dificultad de la receta es obligatoria." });
                if (recetasModel.Ingredientes == null || recetasModel.Ingredientes.Count == 0)
                    return Json(new { success = false, message = "Debe agregar al menos un ingrediente a la receta." });

                recetasModel.Create_At = DateTime.Now;
                recetasModel.Update_At = DateTime.Now;

                //recorre los ingredientes y restar cantidad utilizada
                foreach (var ingrediente in recetasModel.Ingredientes)
                {
                    _context.Ingredientes.Find(ingrediente.Id)!.Cantidad -= ingrediente.Cantidad;
                    if (_context.Ingredientes.Find(ingrediente.Id)!.Cantidad < 0)
                    {
                        return Json(new { success = false, message = $"La cantidad del ingrediente {ingrediente.Nombre} no puede ser negativa." });
                    }
                    _context.Ingredientes.Update(_context.Ingredientes.Find(ingrediente.Id)!);
                    _context.SaveChanges();
                }

                _context.Add(recetasModel);
                _context.SaveChanges();
                await transaction.CommitAsync();
                return Json(new { success = true, message = "Receta ingresada correctamente", Data = recetasModel });
            }
            catch (Exception ex) {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = "Error al guardar transaccion" });                
            }                     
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
            return View(recetasModel);
        }

        // POST: Recetas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Nombre,Descripcion,TiempoPreparacion,Dificultad,Id,Create_At,Update_At,isDelete")] RecetasModel recetasModel)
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
