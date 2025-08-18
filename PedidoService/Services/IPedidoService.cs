using PedidoService.Datos.Entidades;

namespace PedidoService.Services
{
    public interface IPedidoService
    {
        Task<List<Pedido>> ObtenerTodosAsync();
        Task<Pedido?> ObtenerPedidoPorIdAsync(int id);
        Task<Pedido> CrearAsync(Pedido pedido);
        Task<bool> ActualizarAsync(Pedido pedido);
        Task<bool> EliminarPedidoAsync(int id);
        Task<Pedido?> ObtenerPorCodigoAsync(string codigo);
    }
}
