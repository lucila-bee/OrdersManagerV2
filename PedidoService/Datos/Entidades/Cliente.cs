using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace PedidoService.Datos.Entidades
{
    public class Cliente
    {
        public int Id { get; set; }
        
        [Required]
        public int UsuarioId { get; set; } 
        
        [Required]
        [MaxLength(10)]
        public string Codigo { get; set; } 
        
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
        
        [MaxLength(15)]
        public string Telefono { get; set; }
        
        [MaxLength(200)]
        public string Direccion { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [JsonIgnore]
        public virtual Usuario Usuario { get; set; }
        [JsonIgnore]
        public virtual List<Pedido> Pedidos { get; set; } = new(); 
    }
}