using StockService.Datos.Entidades;

namespace StockService.Services
{
    public interface IProductoService
    {
        Task<List<Producto>> ObtenerTodosAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task<Producto> CrearAsync(Producto producto, decimal precioInicial);
        Task<Producto> ActualizarAsync(Producto producto);
        Task<bool> EliminarAsync(int id);
        Task<List<Producto>> BuscarPorCategoriaAsync(string categoria);
        Task<bool> TieneStockDisponibleAsync(int productoId, int cantidad);
    }
}