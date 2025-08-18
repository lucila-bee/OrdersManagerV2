using Common.Pedidoswise.Datos.DTOs;
using PedidoService.Datos.Entidades;
using PedidoService.Datos.Enum;

namespace PedidoService.Datos.Mappers
{

    public class PedidoResponseDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public int? ClienteId { get; set; }
        public PedidoEstado Estado { get; set; }
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public UsuarioBasicoDto Usuario { get; set; } = new();
        public ClienteBasicoDto? Cliente { get; set; }
        public List<ItemDto> Items { get; set; } = new();
    }

    public class UsuarioBasicoDto
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string TipoUsuario { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }

    public class ClienteBasicoDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
    }

    public class ItemDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public ProductoInfoDto? ProductoInfo { get; set; }
    }

    public class ProductoInfoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Talle { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
    public static class PedidoMappers
    {
        public static PedidoResponseDto ToResponseDto(this Pedido pedido)
        {
            return new PedidoResponseDto
            {
                Id = pedido.Id,
                Codigo = pedido.Codigo,
                UsuarioId = pedido.UsuarioId,
                ClienteId = pedido.ClienteId,
                Estado = pedido.Estado,
                Total = pedido.Total,
                CreatedAt = pedido.CreatedAt,
                UpdatedAt = pedido.UpdatedAt,
                Usuario = pedido.Usuario?.ToBasicoDto() ?? new UsuarioBasicoDto(),
                Cliente = pedido.Cliente?.ToBasicoDto(),
                Items = pedido.Items?.Select(i => i.ToDto()).ToList() ?? new()
            };
        }

        public static UsuarioBasicoDto ToBasicoDto(this Usuario usuario)
        {
            return new UsuarioBasicoDto
            {
                Id = usuario.Id,
                NombreUsuario = usuario.NombreUsuario,
                Email = usuario.Email,
                TipoUsuario = usuario.TipoUsuario,
                Activo = usuario.Activo
            };
        }

        public static ClienteBasicoDto ToBasicoDto(this Cliente cliente)
        {
            return new ClienteBasicoDto
            {
                Id = cliente.Id,
                Codigo = cliente.Codigo,
                Nombre = cliente.Nombre,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            };
        }

        public static ItemDto ToDto(this Item item)
        {
            return new ItemDto
            {
                Id = item.Id,
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad,
                PrecioUnitario = item.PrecioUnitario,
                Subtotal = item.Subtotal,
                ProductoInfo = item.ProductoInfo?.ToDto()
            };
        }

        public static ProductoInfoDto ToDto(this ProductoInfo producto)
        {
            return new ProductoInfoDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Categoria = producto.Categoria,
                Talle = producto.Talle,
                Color = producto.Color,
                Activo = producto.Activo
            };
        }
    }
}
