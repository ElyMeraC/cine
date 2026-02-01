using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Cine.Models
{
    public class FuncionModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "La fecha y hora es obligatoria")]
        [Display(Name = "Fecha y Hora de la Función")]

        public DateTime FechaHora { get; set; }

        //Relaciones entre tablas
        [Display(Name = "Pelicula de la Función")] public string Hora { get; set; } = string.Empty;
        public int PeliculaModelId { get; set; }

        public PeliculaModel PeliculaModel { get; set; }
       // public int ClienteMoslId { get; set; }

        //public ClienteModel ClienteModel { get; set; }


    }

}
