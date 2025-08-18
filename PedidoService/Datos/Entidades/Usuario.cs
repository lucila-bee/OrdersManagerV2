using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace PedidoService.Datos.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string NombreUsuario { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Email { get; set; }
        
        [Required]
        public string Password { get; set; } 
        
        [Required]
        [MaxLength(20)]
        public string TipoUsuario { get; set; } 
        
        public bool Activo { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [JsonIgnore]
        public virtual Cliente? Cliente { get; set; } // Nullable
        [JsonIgnore]
        public virtual List<Pedido> PedidosCreados { get; set; } = new();
    }
}