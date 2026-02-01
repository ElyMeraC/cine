using System.ComponentModel.DataAnnotations;

namespace Cine.Models
{
    public class PeliculaModel
    {
        
        public int id { get; set; }
        [Required (ErrorMessage = "El título es obligatorio")]
        [MinLength(5, ErrorMessage = "El título debe tener al menos 5 caracter")]
        [Display(Name = "Título de la Película")]
          
        public string Titulo { get; set; }
        [Required (ErrorMessage = "El género es obligatorio")]
        [MinLength(3, ErrorMessage = "El género debe tener al menos 3 caracteres")] 
        [Display(Name = "Género de la Película")]
        public string Genero { get; set; }
        [Required(ErrorMessage = "La duración es obligatoria")]
        [MinLength(2, ErrorMessage = "La duración debe tener al menos 2 caracteres")]
        [Display(Name = "Duración de la Película")]
        public string Duracion { get; set; }
        [Required(ErrorMessage = "La clasificación es obligatoria")]
        [MinLength(1, ErrorMessage = "La clasificación debe tener al menos 1 carácter")]
        [Display(Name = "Clasificación de la Película")]
        public string Clasificacion { get; set; }

        [Required(ErrorMessage = "El idioma es obligatorio")]
        [MinLength(3, ErrorMessage = "El idioma debe tener al menos 3 caracteres")]
        [Display(Name = "Idioma de la Película")]
        public string Idioma { get; set; }


        [Required(ErrorMessage = "La sinopsis es obligatoria")]
        [MinLength(10, ErrorMessage = "La sinopsis debe tener al menos 10 caracteres")]
        [Display(Name = "Sinopsis de la Película")]
        public string PosterUrl { get; set; }

        //Relaciones entre tablas

        
    }
}
