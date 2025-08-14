using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StockService.Datos.Entidades;
using System.Data;

namespace StockService.Datos
{
    public class StockDbContext : DbContext
    {
        private readonly string _connectionString;

        public StockDbContext(DbContextOptions<StockDbContext> options) : base(options)
        {
            _connectionString = Database.GetConnectionString();
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<PrecioHistorico> PreciosHistoricos { get; set; }
        public DbSet<MovimientoStock> MovimientosStock { get; set; }
        public DbSet<StockActual> StocksActuales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(100);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.Categoria).HasMaxLength(50);
                entity.Property(e => e.Talle).HasMaxLength(20);
                entity.Property(e => e.Color).HasMaxLength(30);

                entity.HasMany(e => e.PreciosHistoricos)
                      .WithOne(ph => ph.Producto)
                      .HasForeignKey(ph => ph.ProductoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.MovimientosStock)
                      .WithOne(ms => ms.Producto)
                      .HasForeignKey(ms => ms.ProductoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PrecioHistorico>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Precio).HasPrecision(18, 2);
                entity.Property(e => e.UsuarioModificacion).HasMaxLength(50);

                entity.HasOne(e => e.Producto)
                      .WithMany(p => p.PreciosHistoricos)
                      .HasForeignKey(e => e.ProductoId)
                      .OnDelete(DeleteBehavior.Cascade);

                //  Para consultas de precio actual
                entity.HasIndex(e => new { e.ProductoId, e.FechaDesde, e.FechaHasta })
                      .HasDatabaseName("IX_PrecioHistorico_ProductoId_Fechas");
            });

            modelBuilder.Entity<MovimientoStock>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TipoMovimiento).HasMaxLength(20);
                entity.Property(e => e.Motivo).HasMaxLength(200);

                entity.HasOne(e => e.Producto)
                      .WithMany(p => p.MovimientosStock)
                      .HasForeignKey(e => e.ProductoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.ProductoId)
                      .HasDatabaseName("IX_MovimientoStock_ProductoId");

                entity.HasIndex(e => e.PedidoId)
                      .HasDatabaseName("IX_MovimientoStock_PedidoId")
                      .HasFilter("[PedidoId] IS NOT NULL");

                entity.HasIndex(e => e.UsuarioId)
                      .HasDatabaseName("IX_MovimientoStock_UsuarioId");
            });

            modelBuilder.Entity<StockActual>(entity =>
            {
                entity.HasKey(e => e.ProductoId);
                entity.ToView("vw_StockActual"); 

                entity.HasOne(e => e.Producto)
                      .WithOne()
                      .HasForeignKey<StockActual>(e => e.ProductoId);
            });
        }

        public async Task<List<MovimientoStock>> ObtenerMovimientosPorProductoAsync(int productoId)
        {
            var parametro = new SqlParameter("@ProductoId", productoId);
            return await MovimientosStock
                .FromSqlRaw("EXEC sp_ObtenerMovimientosStock @ProductoId", parametro)
                .ToListAsync();
        }

        public async Task<bool> ActualizarStockAsync(int productoId, int cantidad, string tipoMovimiento, string motivo, int? pedidoId = null)
        {
            var parametros = new[]
            {
                new SqlParameter("@ProductoId", productoId),
                new SqlParameter("@Cantidad", cantidad),
                new SqlParameter("@TipoMovimiento", tipoMovimiento),
                new SqlParameter("@Motivo", motivo ?? (object)DBNull.Value),
                new SqlParameter("@PedidoId", pedidoId ?? (object)DBNull.Value),
                new SqlParameter("@Usuario", "Sistema") 
            };

            var result = await Database.ExecuteSqlRawAsync(
                "EXEC sp_ActualizarStock @ProductoId, @Cantidad, @TipoMovimiento, @Motivo, @PedidoId, @Usuario",
                parametros);

            return result > 0;
        }

        public async Task<decimal?> ObtenerPrecioActualAsync(int productoId)
        {
            return await PreciosHistoricos
                .Where(ph => ph.ProductoId == productoId && ph.FechaHasta == null)
                .OrderByDescending(ph => ph.FechaDesde)
                .Select(ph => ph.Precio)
                .FirstOrDefaultAsync();
        }

        public async Task<Dictionary<int, decimal>> ObtenerPreciosActualesAsync(List<int> productosIds)
        {
            return await PreciosHistoricos
                .Where(ph => productosIds.Contains(ph.ProductoId) && ph.FechaHasta == null)
                .GroupBy(ph => ph.ProductoId)
                .ToDictionaryAsync(
                    g => g.Key,
                    g => g.OrderByDescending(ph => ph.FechaDesde).First().Precio
                );
        }
    }
}