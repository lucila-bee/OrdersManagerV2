using Microsoft.EntityFrameworkCore;
using PedidoService.Datos;
using PedidoService.Datos.Entidades;
using PedidoService.Services;

namespace PedidoService.Services.Impl
{
    public class UsuarioService : IUsuarioService
    {
        private readonly PedidoDbContext _context;

        public UsuarioService(PedidoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> ObtenerTodosAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Cliente)
                .Where(u => u.Activo)
                .ToListAsync();
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            return await _context.Usuarios
                .Include(u => u.Cliente)
                .Include(u => u.PedidosCreados)
                .FirstOrDefaultAsync(u => u.Id == id && u.Activo);
        }

        public async Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario)
        {
            return await _context.Usuarios
                .Include(u => u.Cliente)
                .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario && u.Activo);
        }

        public async Task<Usuario> CrearAsync(Usuario usuario)
        {
            usuario.CreatedAt = DateTime.Now;
            usuario.UpdatedAt = DateTime.Now;
            
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario> ActualizarAsync(Usuario usuario)
        {
            usuario.UpdatedAt = DateTime.Now;
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var usuario = await ObtenerPorIdAsync(id);
            if (usuario == null) return false;

            usuario.Activo = false;
            usuario.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ValidarCredencialesAsync(string nombreUsuario, string password)
        {
            var usuario = await ObtenerPorNombreUsuarioAsync(nombreUsuario);
            if (usuario == null) return false;

            return usuario.Password == password;
        }
    }
}