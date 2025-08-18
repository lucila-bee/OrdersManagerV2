using System.ComponentModel.DataAnnotations;

namespace Common.Stockwise.Datos.DTOs
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public decimal Precio { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Categoria { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Talle { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Color { get; set; } = string.Empty;

        [Required]
        public int UsuarioModificacionId { get; set; }

        public bool Activo { get; set; } = true;
    }
}
