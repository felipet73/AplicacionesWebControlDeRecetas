namespace AplicacionesWebControlDeRecetas.Models.Entidades
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using AplicacionesWebControlDeRecetas.Models.Entidades.Base;

    [Table("Recetas")]
    public class RecetasModel : BaseModel
    {       
        [Required]
        public string Nombre { get; set; }

        [Required]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; }

        [Required]
        [Display(Name = "Tiempo de Preparacion (horas)")]
        public int TiempoPreparacion { get; set; } 

        [Required]
        [Display(Name = "Dificultad")]
        public string Dificultad { get; set; }

        public ICollection<IngredientesModel> Ingredientes { get; set; }

        public RecetasModel()
        {
            Ingredientes = new List<IngredientesModel>();
        }
    }
}
