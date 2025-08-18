using System.ComponentModel.DataAnnotations;

namespace Common.Stockwise.Datos.DTOs
{
    public class GetProductoDTO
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

        public bool Activo { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
