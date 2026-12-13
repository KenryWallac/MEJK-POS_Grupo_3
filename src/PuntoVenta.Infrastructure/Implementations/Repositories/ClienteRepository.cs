using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly PuntoVentaContext _context;
        public ClienteRepository(PuntoVentaContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Cliente>> ObtenerTodasAsync()
        {
            return await _context.Clientes.AsNoTracking().ToListAsync();
        }
        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task AddAsync(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Cliente cliente)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> TieneVentasAsync(int clienteId)
        {
            return await _context.Ventas
                .AsNoTracking()
                .AnyAsync(v => v.ClienteId == clienteId);
        }
    }
}
