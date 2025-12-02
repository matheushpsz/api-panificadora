using api_panificadora.Data;
using api_panificadora.DTOs;
using api_panificadora.Entities;
using Microsoft.EntityFrameworkCore;

namespace api_panificadora.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly PaniContext _context;

        public ProdutoService(PaniContext context)
        {
            _context = context;
        }

        public async Task<Produto> Criar(ProdutoDTO dto)
        {
            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao
            };

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<List<Produto>> Listar()
        {
            var produtos = await _context.Produtos.ToListAsync();
            return produtos;
        }

        public async Task<Produto?> Buscar(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            return produto;
        }

        public async Task<bool> Editar(int id, ProdutoDTO dto)
        {
            var produto = await Buscar(id);
            if (produto == null)
            {
                return false;
            }

            produto.Nome = dto.Nome;
            produto.Descricao = dto.Descricao;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Deletar(int id)
        {
            var produto = await Buscar(id);
            if (produto == null)
            {
                return false;
            }

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
