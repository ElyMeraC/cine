using System.ComponentModel.DataAnnotations;

namespace Cine.Models
{
    public class AdministradorModel
    {
        public int id { get; set; }
        //[Required ErrorMessage = "El nombre es obligatorio")]
        //[MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres")]
       // [Display(Name = "Nombre de Administardor")]

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [MinLength(3, ErrorMessage = "El apellido debe tener al menos 3 caracteres")]
        [Display(Name = "Apellido de Administrador")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Phone(ErrorMessage = "El teléfono no es válido")]
        [Display(Name = "Teléfono de Administrador")]

        public string Telefono { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        [Display(Name = "Correo de Administrador")]
        public string Correo { get; set; } 
        
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        [Display(Name = "Contraseña de Administrador")]
        public string Contrasena { get; set; }
        //Relaciones entre tablas


    }
}
