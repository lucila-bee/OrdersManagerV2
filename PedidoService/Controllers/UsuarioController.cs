using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PedidoService.Datos.DTOs;
using PedidoService.Datos.Entidades;
using PedidoService.Services;

namespace PedidoService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly HttpClient httpClient;
        private readonly IUsuarioService us;

        public UsuarioController(IUsuarioService usuarioService, IHttpClientFactory httpClientFactory)
        {
            us = usuarioService;
            httpClient = httpClientFactory.CreateClient("StockService");
        }

        [HttpPost("Registrar")]
        public async Task<ActionResult<bool>> RegistrarUsuario(UsuarioDTO u)
        {
            bool existe = await us.ObtenerPorNombreUsuarioAsync(u.NombreUsuario) != null;

            if (existe == true)
            {
                return BadRequest("El nombre de usuario está usado.");
            }
            else
            {
                Usuario nuevoUsuario = new Usuario
                {
                    NombreUsuario = u.NombreUsuario,
                    Password = u.Password,
                    Email = u.Email,
                    TipoUsuario = u.TipoUsuario
                };
                Usuario usuarioCreado = await us.CrearAsync(nuevoUsuario);

                if (usuarioCreado != null)
                {
                    return Ok(true);
                }
                else
                {
                    return BadRequest("No se pudo crear el usuario.");
                }
            }
        }

        [HttpPut]
        public async Task<ActionResult<bool>> ActualizarUsuario(ActualizarUsuarioDTO au)
        {
            bool existe = await us.ObtenerPorNombreUsuarioAsync(au.NombreUsuario) != null;

            if (existe == true)
            {
                Usuario usuarioAActualizar = await us.ObtenerPorNombreUsuarioAsync(au.NombreUsuario);
                usuarioAActualizar.NombreUsuario = au.NombreUsuario;
                usuarioAActualizar.Password = au.Password;
                usuarioAActualizar.Email = au.Email;
                usuarioAActualizar.TipoUsuario = au.TipoUsuario;
                usuarioAActualizar.Activo = au.Activo;
                usuarioAActualizar = await us.ActualizarAsync(usuarioAActualizar);
                return Ok(true);


            }
            else
            {
                return BadRequest("No se encontró el usuario");
            }
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> Delete(string nombreUsuarioAEliminar)
        {
            Usuario usuarioAEliminar = await us.ObtenerPorNombreUsuarioAsync(nombreUsuarioAEliminar);

            if (usuarioAEliminar != null)
            {
                await us.EliminarAsync(usuarioAEliminar.Id);
                return Ok(true);
            }
            else
            {
                return BadRequest("No se encontró el usuario");
            }
        }
    }

}
