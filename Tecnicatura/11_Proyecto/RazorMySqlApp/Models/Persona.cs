using System.ComponentModel.DataAnnotations;

namespace RazorMySqlApp.Models
{
    public class Persona
    {
        [Key]
        public int idPersonas { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Range(18, 120, ErrorMessage = "La edad debe estar entre 18 y 120 años.")]
        public int Edad { get; set; }
    }
}