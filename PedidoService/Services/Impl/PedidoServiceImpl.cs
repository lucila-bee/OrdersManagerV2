using Microsoft.EntityFrameworkCore;
using PedidoService.Datos;
using PedidoService.Datos.Entidades;
using PedidoService.Datos.Enum;

namespace PedidoService.Services.Impl
{
    public class PedidoServiceImpl : IPedidoService
    {
        private readonly PedidoDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        public PedidoServiceImpl(PedidoDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }
        public async Task<List<Pedido>> ObtenerTodosAsync()
        {
            return await _context.Pedidos
                .Include(p => p.Items)
                .Include(p => p.Usuario)
                .Include(p => p.Cliente)
                .ToListAsync();
        }

        public async Task<Pedido?> ObtenerPedidoPorIdAsync(int id)
        {
            return await _context.Pedidos
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pedido> CrearAsync(Pedido pedido)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return pedido;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Error al crear el pedido: " + ex.Message);
            }
        }
        public async Task<bool> ActualizarAsync(Pedido pedido)
        {
            var existingPedido = await ObtenerPedidoPorIdAsync(pedido.Id);
            if (existingPedido != null)
            {
                existingPedido.Estado = pedido.Estado;
                existingPedido.Total = pedido.Total;
                _context.Pedidos.Update(existingPedido);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> EliminarPedidoAsync(int id)
        {
            var pedido = await ObtenerPedidoPorIdAsync(id);
            if (pedido != null)
            {
                pedido.Estado = PedidoEstado.Cancelado;
                _context.Pedidos.Update(pedido);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Pedido?> ObtenerPorCodigoAsync(string codigo)
        {
            return await _context.Pedidos
                .Include(p => p.Items)
                .Include(p => p.Usuario)
                .Include(p => p.Cliente)
                .FirstOrDefaultAsync(p => p.Codigo == codigo);
        }
    }
}
