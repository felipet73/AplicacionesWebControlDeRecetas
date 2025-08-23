using AplicacionesWebControlDeRecetas.Models.Entidades.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace AplicacionesWebControlDeRecetas.Models.Entidades
{
    [Table("RecetasDetalleModel")]
    public class RecetasDetalleModel : BaseModel
    {
        [Required]
        public int IngredientesModelId { get; set; }
        public IngredientesModel IngredientesModel { get; set; }

        public string Nombre { get; set; }
        [Required]
        public int Cantidad { get; set; }

        [Display(Name = "Recetas")]
        [ForeignKey("RecetasModel")]
        public int RecetasModelId { get; set; }
        [JsonIgnore]
        public RecetasModel RecetasModel { get; set; }

    }
}
