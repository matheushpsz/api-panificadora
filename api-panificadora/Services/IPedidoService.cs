using api_panificadora.DTOs;
using api_panificadora.Entities;

namespace api_panificadora.Services
{
    public interface IPedidoService
    {
        Task<Pedido> Criar(PedidoDTO dto);
        Task<List<Pedido>> Listar();
        Task<Pedido?> Buscar(int id);
        Task<bool> Editar(int id, PedidoDTO dto);
        Task<bool> Deletar(int id);
    }
}
