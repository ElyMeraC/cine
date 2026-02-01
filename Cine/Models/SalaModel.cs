using System.ComponentModel.DataAnnotations;

namespace Cine.Models
{
    public class SalaModel
    {
        public int id { get; set; }
        [Required(ErrorMessage = "El nombre de la sala es obligatorio")]
        [MinLength(1, ErrorMessage = "El nombre de la sala debe tener al menos 1 caracteres")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La capacidad es obligatoria")]
        [Range(1, 100, ErrorMessage = "La capacidad debe estar entre 1 y 100")]
        public int Capacidad { get; set; }
        //Relaciones entre tablas
        [Display(Name = "Pelicula de la Sala")]
        public int PeliculaModelId { get; set; }
        public PeliculaModel peliculaModel { get; set; }
    }
}
