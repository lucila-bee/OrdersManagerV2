using System.ComponentModel.DataAnnotations;

namespace StockService.Datos.Entidades
{
    public class PrecioHistorico
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductoId { get; set; }
        
        [Required]
        public decimal Precio { get; set; }
        
        [Required]
        public DateTime FechaDesde { get; set; }
        
        public DateTime? FechaHasta { get; set; } // Null = vigente
        
        [Required]
        [MaxLength(50)]
        public string UsuarioModificacion { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public virtual Producto Producto { get; set; }
    }
}