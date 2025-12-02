using api_panificadora.DTOs;
using api_panificadora.Entities;

namespace api_panificadora.Services
{
    public interface IClienteService
    {
        Task<Cliente> Criar(ClienteDTO dto);
        Task<List<Cliente>> Listar();
        Task<Cliente?> Buscar(int id);
        Task<bool> Editar(int id, ClienteDTO dto);
        Task<bool> Deletar(int id);
    }
}
