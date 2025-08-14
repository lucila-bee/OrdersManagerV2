using System.ComponentModel.DataAnnotations;

namespace StockService.Datos.Entidades
{
    public class MovimientoStock
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductoId { get; set; }
        
        [Required]
        public int Cantidad { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string TipoMovimiento { get; set; } // "Entrada", "Reserva", "Venta", "Liberacion", "Ajuste"
        
        [MaxLength(200)]
        public string Motivo { get; set; } // "Compra a proveedor", "Pedido #123", etc.
        
        public int? PedidoId { get; set; } 
        
        public DateTime FechaMovimiento { get; set; } = DateTime.Now;
        public int UsuarioId { get; set; }
        
        public virtual Producto Producto { get; set; }
    }
}