using Microsoft.AspNetCore.Mvc;
using api_panificadora.DTOs;
using api_panificadora.Services;

[ApiController]
[Route("api/pedido")]
public class PedidoController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidoController(IPedidoService service)
    {
        _service = service;
    }

    [HttpPost("criar")] // POST: /api/pedido/criar
    public async Task<IActionResult> Criar(PedidoDTO dto)
    {
        var pedido = await _service.Criar(dto);
        return Ok(new
        {
            Mensagem = "Pedido criado com sucesso!",
            PedidoId = pedido.Id
        });
    }

    [HttpGet("listar")] // GET: /api/pedido/listar
    public async Task<IActionResult> Listar()
    {
        var pedidos = await _service.Listar();
        return Ok(pedidos);
    }

    [HttpGet("buscar/{id}")] // GET: /api/pedido/buscar/1
    public async Task<IActionResult> Buscar(int id)
    {
        var pedido = await _service.Buscar(id);
        if (pedido == null)
        {
            return NotFound("Pedido não encontrado");
        }

        return Ok(pedido);
    }

    [HttpPut("editar/{id}")] // PUT: /api/pedido/editar/1
    public async Task<IActionResult> Editar(int id, PedidoDTO dto)
    {
        var resultado = await _service.Editar(id, dto);
        if (!resultado)
        {
            return NotFound("Pedido não encontrado");
        }

        return Ok("Pedido editado");
    }

    [HttpDelete("deletar/{id}")] // DELETE: /api/pedido/deletar/1
    public async Task<IActionResult> Deletar(int id)
    {
        var resultado = await _service.Deletar(id);
        if (!resultado)
        {
            return NotFound("Pedido não encontrado");
        }

        return Ok("Pedido deletado");
    }
}
