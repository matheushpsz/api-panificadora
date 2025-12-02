using Microsoft.AspNetCore.Mvc;
using api_panificadora.DTOs;
using api_panificadora.Services;

[ApiController]
[Route("api/produto")]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutoController(IProdutoService service)
    {
        _service = service;
    }

    [HttpPost("criar")] // POST: /api/produto/criar
    public async Task<IActionResult> Criar(ProdutoDTO dto)
    {
        var produto = await _service.Criar(dto);
        return Ok(new
        {
            Mensagem = "Produto criado com sucesso!",
            ProdutoId = produto.Id
        });
    }

    [HttpGet("listar")] // GET: /api/produto/listar
    public async Task<IActionResult> Listar()
    {
        var produtos = await _service.Listar();
        return Ok(produtos);
    }

    [HttpGet("buscar/{id}")] // GET: /api/produto/buscar/1
    public async Task<IActionResult> Buscar(int id)
    {
        var produto = await _service.Buscar(id);
        if (produto == null)
        {
            return NotFound("Produto não encontrado");
        }

        return Ok(produto);
    }

    [HttpPut("editar/{id}")] // PUT: /api/produto/editar/1
    public async Task<IActionResult> Editar(int id, ProdutoDTO dto)
    {
        var resultado = await _service.Editar(id, dto);
        if (!resultado)
        {
            return NotFound("Produto não encontrado");
        }

        return Ok("Produto editado");
    }

    [HttpDelete("deletar/{id}")] // DELETE: /api/produto/deletar/1
    public async Task<IActionResult> Deletar(int id)
    {
        var resultado = await _service.Deletar(id);
        if (!resultado)
        {
            return NotFound("Produto não encontrado");
        }

        return Ok("Produto deletado");
    }
}
