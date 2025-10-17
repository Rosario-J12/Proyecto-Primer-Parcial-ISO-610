using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControlAsistencia.Models
{
    [Table("Asistencias")]
    public class Asistencia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Persona")]
        public int PersonaId { get; set; }

        [Required]
        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [ForeignKey("PersonaId")]
        public virtual Persona Persona { get; set; }
    }
}