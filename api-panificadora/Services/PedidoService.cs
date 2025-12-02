using api_panificadora.Data;
using api_panificadora.DTOs;
using api_panificadora.Entities;
using Microsoft.EntityFrameworkCore;

namespace api_panificadora.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly PaniContext _context;

        public PedidoService(PaniContext context)
        {
            _context = context;
        }

        public async Task<Pedido> Criar(PedidoDTO dto)
        {
            var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
            if (cliente == null)
            {
                throw new Exception("Cliente não encontrado");
            }

            var pedido = new Pedido
            {
                Cliente = cliente
            };

            foreach (var item in dto.Itens)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoId);
                if (produto == null)
                {
                    throw new Exception($"Produto {item.ProdutoId} não encontrado");
                }

                pedido.Itens.Add(new PedidoItem
                {
                    ProdutoId = produto.Id,
                    ProdutoNome = produto.Nome,
                    Quantidade = item.Quantidade
                });
            }

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }

        public async Task<List<Pedido>> Listar()
        {
            var pedidos = await _context.Pedidos
                                        .Include(p => p.Cliente)
                                        .ToListAsync();
            return pedidos;
        }

        public async Task<Pedido?> Buscar(int id)
        {
            var pedido = await _context.Pedidos
                                       .Include(p => p.Cliente)
                                       .FirstOrDefaultAsync(p => p.Id == id);
            return pedido;
        }

        public async Task<bool> Editar(int id, PedidoDTO dto)
        {
            var pedido = await _context.Pedidos
                                       .Include(p => p.Cliente)
                                       .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
            {
                return false;
            }

            var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
            if (cliente == null)
            {
                throw new Exception("Cliente não encontrado");
            }

            pedido.Cliente = cliente;
            pedido.Itens.Clear();

            foreach (var item in dto.Itens)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoId);
                if (produto == null)
                {
                    throw new Exception($"Produto {item.ProdutoId} não encontrado");
                }

                pedido.Itens.Add(new PedidoItem
                {
                    ProdutoId = produto.Id,
                    ProdutoNome = produto.Nome,
                    Quantidade = item.Quantidade
                });
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Deletar(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null)
            {
                return false;
            }

            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
