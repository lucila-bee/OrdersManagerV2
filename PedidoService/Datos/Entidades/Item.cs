using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace PedidoService.Datos.Entidades
{
    public class Item
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public int ProductoId { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        public decimal PrecioUnitario { get; set; } // Se guarda el precio AL MOMENTO del pedido

        public decimal Subtotal => Cantidad * PrecioUnitario;

        [JsonIgnore]
        public virtual Pedido Pedido { get; set; } = new();

        // Navigation property a la información del producto
        public virtual ProductoInfo ProductoInfo { get; set; } = new();
    }
}