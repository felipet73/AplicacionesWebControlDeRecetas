namespace AplicacionesWebControlDeRecetas.Models.Entidades
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using AplicacionesWebControlDeRecetas.Models.Entidades.Base;

    [Table("Ingredientes")]
    public class IngredientesModel:BaseModel
    {                
        [Required]
        [Display(Name ="Nombre")]
        public string Nombre { get; set; }
        [Required]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }
        [Required]
        [Display(Name = "Unidad")]
        public string Unidad { get; set; }
        [Required]
        [Display(Name = "Calorias")]
        public int Calorias { get; set; }
    }
}
