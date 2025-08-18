using Common.Pedidoswise.Datos.DTOs;
using PedidoService.Datos.Entidades;
using PedidoService.Datos.Enum;
using System.ComponentModel.DataAnnotations;

namespace PedidoService.Datos.DTOs
{
    public class CrearPedidoDTO
    {

        [Required]
        [MaxLength(20)]
        public string Codigo { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        public int? ClienteId { get; set; }

        [Required]
        public PedidoEstado Estado { get; set; } = PedidoEstado.Pendiente;
        public List<ItemDTO> Items { get; set; } = new();
    }
}
