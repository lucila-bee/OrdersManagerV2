using StockService.Datos;

namespace StockService.Services
{
    public class PrecioService
    {
        private readonly StockDbContext _context;

        public PrecioService(StockDbContext context)
        {
            _context = context;
        }

        public decimal ObtenerPrecioPorFecha(int productoId, DateTime fecha)
        {
            return _context.PreciosHistoricos
                .Where(p => p.ProductoId == productoId)
                .Where(p => p.FechaDesde <= fecha)
                .Where(p => p.FechaHasta == null || p.FechaHasta >= fecha)
                .OrderByDescending(p => p.FechaDesde)
                .FirstOrDefault()?.Precio ?? 0;
        }
    }
}