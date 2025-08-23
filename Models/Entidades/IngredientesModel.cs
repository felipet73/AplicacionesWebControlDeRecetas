namespace AplicacionesWebControlDeRecetas.Models.Entidades
{
    using System.ComponentModel.DataAnnotations;
    using AplicacionesWebControlDeRecetas.Models.Entidades.Base;

    public class IngredientesModel:BaseModel
    {                
        [Required]
        [Display(Name ="Nombre")]
        public string Nombre { get; set; }
        [Required]
        [Display(Name = "Cantidad")]
        public decimal Cantidad { get; set; }
        [Required]
        [Display(Name = "Unidad")]
        public string Unidad { get; set; }
        [Required]
        [Display(Name = "Calorias")]
        public int Calorias { get; set; }
    }
}
