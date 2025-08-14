using Microsoft.EntityFrameworkCore;
using StockService.Datos;
using StockService.Datos.Entidades;

namespace StockService.Services.Impl
{
    public class ProductoService : IProductoService
    {
        private readonly StockDbContext _context;

        public ProductoService(StockDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _context.Productos
                .Include(p => p.PreciosHistoricos.Where(ph => ph.FechaHasta == null))
                .Where(p => p.Activo)
                .ToListAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos
                .Include(p => p.PreciosHistoricos)
                .Include(p => p.MovimientosStock)
                .FirstOrDefaultAsync(p => p.Id == id && p.Activo);
        }

        public async Task<Producto> CrearAsync(Producto producto, decimal precioInicial)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                producto.CreatedAt = DateTime.Now;
                producto.UpdatedAt = DateTime.Now;
                
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();

                var precioHistorico = new PrecioHistorico
                {
                    ProductoId = producto.Id,
                    Precio = precioInicial,
                    FechaDesde = DateTime.Now,
                    UsuarioModificacion = "Sistema" 
                };
                
                _context.PreciosHistoricos.Add(precioHistorico);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return producto;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Producto> ActualizarAsync(Producto producto)
        {
            producto.UpdatedAt = DateTime.Now;
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var producto = await ObtenerPorIdAsync(id);
            if (producto == null) return false;

            producto.Activo = false;
            producto.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Producto>> BuscarPorCategoriaAsync(string categoria)
        {
            return await _context.Productos
                .Include(p => p.PreciosHistoricos.Where(ph => ph.FechaHasta == null))
                .Where(p => p.Categoria == categoria && p.Activo)
                .ToListAsync();
        }

        public async Task<bool> TieneStockDisponibleAsync(int productoId, int cantidad)
        {
            var stock = await _context.StocksActuales
                .FirstOrDefaultAsync(s => s.ProductoId == productoId);
            
            return stock != null && stock.StockDisponible >= cantidad;
        }
    }
}