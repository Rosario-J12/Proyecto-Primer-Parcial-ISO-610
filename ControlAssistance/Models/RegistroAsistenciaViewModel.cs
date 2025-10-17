using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ControlAsistencia.Models
{
    public class RegistroAsistenciaViewModel
    {
        [Required]
        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        public List<PersonaAsistenciaItem> Personas { get; set; }

        public RegistroAsistenciaViewModel()
        {
            Fecha = DateTime.Today;
            Personas = new List<PersonaAsistenciaItem>();
        }
    }

    public class PersonaAsistenciaItem
    {
        public int PersonaId { get; set; }
        public string NombreCompleto { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }
    }
}