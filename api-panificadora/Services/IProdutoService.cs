using api_panificadora.DTOs;
using api_panificadora.Entities;

namespace api_panificadora.Services
{
    public interface IProdutoService
    {
        Task<Produto> Criar(ProdutoDTO dto);
        Task<List<Produto>> Listar();
        Task<Produto?> Buscar(int id);
        Task<bool> Editar(int id, ProdutoDTO dto);
        Task<bool> Deletar(int id);
    }
}
