using Common.Stockwise.Datos.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PedidoService.Datos.DTOs;
using PedidoService.Datos.Entidades;
using PedidoService.Datos.Mappers;
using PedidoService.Services;
using System.Net.Http;

namespace PedidoService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IPedidoService ps;
        public PedidoController(IPedidoService pedidoService, IHttpClientFactory httpClientFactory)
        {
            ps = pedidoService;
            _httpClientFactory = httpClientFactory;
        }
        [HttpPost("Crear")]
        public async Task<ActionResult<bool>> CrearPedido(CrearPedidoDTO p)
        {
            var httpClient = _httpClientFactory.CreateClient("StockService");
            bool existe = await ps.ObtenerPorCodigoAsync(p.Codigo) != null;
            if (existe == true)
            {
                return BadRequest("El pedido ya existe.");
            }
            else
            {
                List<Item> items = p.Items.Select(i => new Item
                {
                    ProductoId = i.ProductoId,
                    Cantidad = i.Cantidad,
                    PrecioUnitario = 0
                }).ToList();
                decimal total = 0;
                if (items.Count == 0)
                {
                    return BadRequest("El pedido debe contener al menos un item.");
                }
                else
                {
                    foreach (var item in items)
                    {
                        if (item.Cantidad <= 0)
                        {
                            return BadRequest("La cantidad de cada item debe ser mayor a cero.");
                        }
                        var producto = await httpClient.GetAsync($"api/Producto/{item.ProductoId}");
                        if (!producto.IsSuccessStatusCode)
                        {
                            return NotFound($"Producto con ID {item.ProductoId} no encontrado.");
                        }
                        var productoData = await producto.Content.ReadFromJsonAsync<GetProductoDTO>();
                        if (productoData != null)
                        {
                            item.PrecioUnitario = productoData.Precio;
                        }
                        if (item.PrecioUnitario <= 0)
                        {
                            return BadRequest("El precio unitario de cada item debe ser mayor a cero.");
                        }
                        total += item.PrecioUnitario * item.Cantidad;
                        item.ProductoInfo = null!;
                    }
                }

                Pedido nuevoPedido = new Pedido
                {
                    Codigo = p.Codigo,
                    UsuarioId = p.UsuarioId,
                    ClienteId = p.ClienteId,
                    Estado = p.Estado,
                    Total = total,
                    Items = items,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                Pedido pedidoCreado = await ps.CrearAsync(nuevoPedido);
                if (pedidoCreado != null)
                {
                    return Ok(true);
                }
                else
                {
                    return BadRequest("No se pudo crear el pedido.");
                }
            }
        }
        [HttpPut("Actualizar")]
        public async Task<ActionResult<bool>> ActualizarPedido(PedidoDTO p)
        {
            bool existe = await ps.ObtenerPorCodigoAsync(p.Codigo) != null;
            if (existe == true)
            {
                Pedido pedidoAActualizar = await ps.ObtenerPorCodigoAsync(p.Codigo);
                pedidoAActualizar.Estado = p.Estado;
                pedidoAActualizar.Total = p.Total;
                bool actualizado = await ps.ActualizarAsync(pedidoAActualizar);
                if (actualizado)
                {
                    return Ok(true);
                }
                else
                {
                    return BadRequest("No se pudo actualizar el pedido.");
                }
            }
            else
            {
                return NotFound("Pedido no encontrado.");
            }
        }

        [HttpGet("ObtenerTodos")]
        public async Task<ActionResult<List<PedidoResponseDto>>> ObtenerPedidos()
        {
            var pedidos = await ps.ObtenerTodosAsync();
            var dtos = pedidos.Select(p => p.ToResponseDto()).ToList();
            return Ok(dtos);
        }

        [HttpDelete("Eliminar/{codigo}")]
        public async Task<ActionResult<bool>> EliminarPedido(string codigo)
        {
            var pedido = await ps.ObtenerPorCodigoAsync(codigo);
            if (pedido == null)
            {
                return NotFound("Pedido no encontrado.");
            }
            bool eliminado = await ps.EliminarPedidoAsync(pedido.Id);
            if (eliminado)
            {
                return Ok(true);
            }
            else
            {
                return BadRequest("No se pudo eliminar el pedido.");
            }
        }
    }
}
