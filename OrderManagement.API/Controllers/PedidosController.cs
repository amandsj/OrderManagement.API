using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.Application.DTOs.Pedidos;
using OrderManagement.API.Application.Services;

namespace OrderManagement.API.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _service;

        public PedidosController(PedidoService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult CriarPedido(CriarPedidoDto dto)
        {
            try
            {
                var pedido = _service.CriarPedido(dto);
                return Ok(pedido);
            }
            catch (KeyNotFoundException ex) 
            { 
                return NotFound(ex.Message); 
            }
            catch (ArgumentException ex)
            { 
                return BadRequest(ex.Message);
            }



        }
    }

}
