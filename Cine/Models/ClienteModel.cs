using System.ComponentModel.DataAnnotations;

namespace Cine.Models
{
    public class ClienteModel
    {
        public int id { get; set; }

        [Required(ErrorMessage= "Nombre Requerido")]
        [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres")]
        [Display(Name = "Nombre del Cliente")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Apellido Requerido")]
        [MinLength(3, ErrorMessage = "El apellido debe tener al menos 3 caracteres")]
        [Display(Name = "Apellido del Cliente")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "Teléfono Requerido")]
        [Phone(ErrorMessage = "El teléfono no es válido")]
        [Display(Name = "Teléfono del Cliente")]
        public string Telefono { get; set; }
        [Required(ErrorMessage = "Correo Requerido")]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        [Display(Name = "Correo del Cliente")]
        public string Correo { get; set; }
      
        //Relaciones entre tablas   

        public int PeliculaModel { get; set; }
        public PeliculaModel peliculaModel { get; set; }
    }
}
