using api_panificadora.Data;
using api_panificadora.DTOs;
using api_panificadora.Entities;
using Microsoft.EntityFrameworkCore;

namespace api_panificadora.Services
{
    public class ClienteService : IClienteService
    {
        private readonly PaniContext _context;

        public ClienteService(PaniContext context)
        {
            _context = context;
        }

        public async Task<Cliente> Criar(ClienteDTO dto)
        {
            var cliente = new Cliente
            {
                Nome = dto.Nome,
                Endereco = dto.Endereco,
                Documento = dto.Documento
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<List<Cliente>> Listar()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return clientes;
        }

        public async Task<Cliente?> Buscar(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            return cliente;
        }

        public async Task<bool> Editar(int id, ClienteDTO dto)
        {
            var cliente = await Buscar(id);
            if (cliente == null)
            {
                return false;
            }

            cliente.Nome = dto.Nome;
            cliente.Endereco = dto.Endereco;
            cliente.Documento = dto.Documento;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Deletar(int id)
        {
            var cliente = await Buscar(id);
            if (cliente == null)
            {
                return false;
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
