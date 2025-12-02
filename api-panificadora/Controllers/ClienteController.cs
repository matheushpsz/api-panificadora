using Microsoft.AspNetCore.Mvc;
using api_panificadora.DTOs;
using api_panificadora.Services;

[ApiController]
[Route("api/cliente")]
public class ClienteController : ControllerBase
{
    private readonly IClienteService _service;

    public ClienteController(IClienteService service)
    {
        _service = service;
    }

    [HttpPost("criar")] // POST: /api/cliente/criar
    public async Task<IActionResult> Criar(ClienteDTO dto)
    {
        var cliente = await _service.Criar(dto);
        return Ok(new
        {
            Mensagem = "Cliente criado com sucesso!",
            ClienteId = cliente.Id
        });
    }

    [HttpGet("listar")] // GET: /api/cliente/listar
    public async Task<IActionResult> Listar()
    {
        var clientes = await _service.Listar();
        return Ok(clientes);
    }

    [HttpGet("buscar/{id}")] // GET: /api/cliente/buscar/1
    public async Task<IActionResult> Buscar(int id)
    {
        var cliente = await _service.Buscar(id);
        if (cliente == null)
        {
            return NotFound("Cliente não encontrado");
        }

        return Ok(cliente);
    }

    [HttpPut("editar/{id}")] // PUT: /api/cliente/editar/1
    public async Task<IActionResult> Editar(int id, ClienteDTO dto)
    {
        var resultado = await _service.Editar(id, dto);
        if (!resultado)
        {
            return NotFound("Cliente não encontrado");
        }

        return Ok("Cliente editado");
    }

    [HttpDelete("deletar/{id}")] // DELETE: /api/cliente/deletar/1
    public async Task<IActionResult> Deletar(int id)
    {
        var resultado = await _service.Deletar(id);
        if (!resultado)
        {
            return NotFound("Cliente não encontrado");
        }

        return Ok("Cliente deletado");
    }
}
