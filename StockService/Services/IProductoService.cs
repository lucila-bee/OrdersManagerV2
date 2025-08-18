using StockService.Datos.Entidades;

namespace StockService.Services
{
    public interface IProductoService
    {
        Task<List<Producto>> ObtenerTodosAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task<Producto> CrearAsync(Producto producto, decimal precioInicial, int usuarioModificacionId);
        Task<Producto> ActualizarAsync(Producto producto, decimal precioNuevo, int usuarioModificacionId); 
        Task<bool> EliminarAsync(int id);
        Task<List<Producto>> BuscarPorCategoriaAsync(string categoria);
        Task<bool> TieneStockDisponibleAsync(int productoId, int cantidad);
        Task<PrecioHistorico> ObtenerUltimoPrecioPorProductoAsync(int productoId);
        Task<decimal> ObtenerPrecioPorFecha(int productoId, DateTime fecha);
    }
}