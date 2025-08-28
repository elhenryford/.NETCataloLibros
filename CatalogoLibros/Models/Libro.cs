using System.ComponentModel.DataAnnotations;

namespace CatalogoLibros.Models
{
    public class Libro
    {
        [Key]
        [Required]
        public string ISBN { get; set; } = string.Empty;

        [Required]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Autor { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime FechaPublicacion { get; set; }
    }
}
