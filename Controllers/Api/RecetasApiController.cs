using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AplicacionesWebControlDeRecetas.Data;
using AplicacionesWebControlDeRecetas.Models.Entidades;

namespace AplicacionesWebControlDeRecetas.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecetasApiController : ControllerBase
    {
        private readonly RecetasDbContext _context;

        public RecetasApiController(RecetasDbContext context)
        {
            _context = context;
        }

        // POST: api/RecetasApi
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<JsonResult> PostRecetasModel(RecetasModel recetasModel)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (recetasModel == null)
                    return new JsonResult(new { success = false, message = "Receta no puede ser nula." });
                if (recetasModel.Nombre == null || recetasModel.Nombre.Trim() == "")
                    return new JsonResult(new { success = false, message = "El nombre de la receta es obligatorio." });
                if (recetasModel.Descripcion == null || recetasModel.Descripcion.Trim() == "")
                    return new JsonResult(new { success = false, message = "La descripción de la receta es obligatoria." });
                if (recetasModel.TiempoPreparacion <= 0)
                    return new JsonResult(new { success = false, message = "El tiempo de preparación debe ser mayor a cero." });
                if (recetasModel.Dificultad == null || recetasModel.Dificultad.Trim() == "")
                    return new JsonResult(new { success = false, message = "La dificultad de la receta es obligatoria." });
                if (recetasModel.Ingredientes == null || recetasModel.Ingredientes.Count == 0)
                    return new JsonResult(new { success = false, message = "Debe agregar al menos un ingrediente a la receta." });

                recetasModel.Create_At = DateTime.Now;
                recetasModel.Update_At = DateTime.Now;
                
                _context.Add(recetasModel);
                _context.SaveChanges();
                await transaction.CommitAsync();
                return new JsonResult(new { success = true, message = "Receta ingresada correctamente", Data = recetasModel });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new JsonResult(new { success = false, message = "Error al guardar transaccion" });
            }

        }


    }
}
