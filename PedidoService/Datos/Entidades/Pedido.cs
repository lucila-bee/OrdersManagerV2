using System.ComponentModel.DataAnnotations;

namespace PedidoService.Datos.Entidades
{
    public class Pedido
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; }
        
        [Required]
        public int UsuarioId { get; set; } // Interno o cliente
        
        public int? ClienteId { get; set; } // Puede ser pedido interno sin cliente específico
        
        [Required]
        [MaxLength(20)]
        public string Estado { get; set; } = "Pendiente"; // "Pendiente", "Confirmado", "Cancelado"
        
        public decimal Total { get; set; } // Se calcula al guardar
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual Usuario Usuario { get; set; } // Quien creó
        public virtual Cliente? Cliente { get; set; } // Para quien es (nullable)
        public virtual List<Item> Items { get; set; } = new();
    }
}
