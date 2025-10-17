using ControlAsistencia.Controllers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlAsistencia.Models
{
    [Table("Personas")]
    public class Persona
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder 100 caracteres")]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; }

        [Display(Name = "Nombre Completo")]
        public string NombreCompleto
        {
            get { return Nombre + " " + Apellido; }
        }

        public virtual ICollection Asistencias { get; set; }

        public Persona()
        {
            Asistencias=new List<Persona>();
        }
    }
}