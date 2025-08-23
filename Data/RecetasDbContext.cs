using Microsoft.EntityFrameworkCore;
using AplicacionesWebControlDeRecetas.Models.Entidades;

namespace AplicacionesWebControlDeRecetas.Data
{
    public class RecetasDbContext:DbContext
    {
        public RecetasDbContext(DbContextOptions op) : base(op) { }
        public DbSet<IngredientesModel> Ingredientes { get; set; }
        public DbSet<RecetasModel> Recetas { get; set; }
    }
}
