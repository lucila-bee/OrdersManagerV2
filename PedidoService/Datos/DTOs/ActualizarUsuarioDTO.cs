using System.ComponentModel.DataAnnotations;

namespace PedidoService.Datos.DTOs
{
    public class ActualizarUsuarioDTO
    {
        [Required]
        [MaxLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; } // Hash, no texto plano

        [Required]
        [MaxLength(20)]
        public string TipoUsuario { get; set; } // "Interno", "Cliente"

        public bool Activo { get; set; } = true;
    }
}
