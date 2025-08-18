using PedidoService.Datos.Entidades;
using PedidoService.Datos.Enum;
using System.ComponentModel.DataAnnotations;

namespace PedidoService.Datos.DTOs
{
    public class PedidoDTO
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        public int? ClienteId { get; set; }

        [Required]
        [MaxLength(20)]
        public PedidoEstado Estado { get; set; } = PedidoEstado.Pendiente;

        public decimal Total { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public List<Item> Items { get; set; } = new();
    }
}
