using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockService.Services;
using StockService.Datos.Entidades;
using Common.Stockwise.Datos.DTOs;

namespace StockService.Controllers
{ 
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService ps;
        private readonly HttpClient _httpClient;

        public ProductoController(IProductoService productoService, IHttpClientFactory httpClientFactory)
        {
            ps = productoService;
            _httpClient = httpClientFactory.CreateClient("StockService");
        }

        [HttpPost("Crear")]
        public async Task<ActionResult<bool>> CrearProducto(ProductoDTO p)
        {
            bool existe = await ps.ObtenerPorIdAsync(p.Id) != null;

            if (existe == true)
            {
                return BadRequest("El producto ya existe.");
            }
            else
            {
                
                Producto nuevoProducto = new Producto
                {
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Categoria = p.Categoria,
                    Talle = p.Talle,
                    Color = p.Color,
                };
                Producto productoCreado = await ps.CrearAsync(nuevoProducto, p.Precio, p.UsuarioModificacionId);

                if (productoCreado != null)
                {
                    return Ok(true);
                }
                else
                {
                    return BadRequest("No se pudo crear el producto.");
                }
            }
        }
        [HttpPut("Actualizar")]
        public async Task<ActionResult<bool>> ActualizarProducto(ProductoDTO p)
        {
            bool existe = await ps.ObtenerPorIdAsync(p.Id) != null;
            if (existe == true)
            {
                Producto productoAActualizar = await ps.ObtenerPorIdAsync(p.Id);
                productoAActualizar.Nombre = p.Nombre;
                productoAActualizar.Descripcion = p.Descripcion;
                productoAActualizar.Categoria = p.Categoria;
                productoAActualizar.Talle = p.Talle;
                productoAActualizar.Color = p.Color;
                Producto productoActualizado = await ps.ActualizarAsync(productoAActualizar, p.Precio, p.UsuarioModificacionId);
                if (productoActualizado != null)
                {
                    return Ok(true);
                }
                else
                {
                    return BadRequest("No se pudo actualizar el producto.");
                }
            }
            else
            {
                return NotFound("El producto no existe.");
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> EliminarProducto(int id)
        {
            bool eliminado = await ps.EliminarAsync(id);
            if (eliminado)
            {
                return Ok(true);
            }
            else
            {
                return NotFound("El producto no existe o no se pudo eliminar.");
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<GetProductoDTO>> ObtenerProductoPorId(int id)
        {
            Producto? producto = await ps.ObtenerPorIdAsync(id);
            PrecioHistorico? ultimoPrecio = await ps.ObtenerUltimoPrecioPorProductoAsync(id);
            decimal precioActual = 0;
            if (ultimoPrecio != null)
            {
                precioActual = ultimoPrecio.Precio;
            }
            if (producto != null)
            {
                GetProductoDTO dto = new GetProductoDTO
                {
                    Id = producto.Id,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Categoria = producto.Categoria,
                    Talle = producto.Talle,
                    Color = producto.Color,
                    Activo = producto.Activo,
                    Precio = precioActual,
                    CreatedAt = producto.CreatedAt,
                    UpdatedAt = producto.UpdatedAt
                };
                return Ok(dto);
            }
            else
            {
                return NotFound("El producto no existe.");
            }
        }
        //Get de precio de producto por id de producto
        [HttpGet("Precio/{id}")]
        public async Task<ActionResult<decimal>> ObtenerPrecioPorId(int id)
        {
            PrecioHistorico? ultimoPrecio = await ps.ObtenerUltimoPrecioPorProductoAsync(id);
            if (ultimoPrecio != null)
            {
                return Ok(ultimoPrecio.Precio);
            }
            else
            {
                return NotFound("El producto no existe.");
            }
        }
    }
}