
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public Task<IEnumerable<Cliente>> ObtenerTodosAsync()
            => _clienteRepository.ObtenerTodasAsync();

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            ValidarId(id);
            return await _clienteRepository.ObtenerPorIdAsync(id);
        }

        public async Task CrearAsync(Cliente cliente)
        {
            ValidarCliente(cliente);
            Normalizar(cliente);
            await _clienteRepository.AddAsync(cliente);
        }

        public async Task ActualizarAsync(Cliente cliente)
        {
            ValidarCliente(cliente);
            ValidarId(cliente.Id);

            var existente = await _clienteRepository.ObtenerPorIdAsync(cliente.Id)
                ?? throw new InvalidOperationException("El cliente indicado no existe.");

            existente.Nombre = cliente.Nombre.Trim();
            existente.CedulaRnc = cliente.CedulaRnc.Trim();
            existente.Telefono = cliente.Telefono.Trim();
            existente.Correo = cliente.Correo.Trim();

            await _clienteRepository.UpdateAsync(existente);
        }

        public async Task EliminarAsync(int id)
        {
            ValidarId(id);
            var cliente = await _clienteRepository.ObtenerPorIdAsync(id)
                ?? throw new InvalidOperationException("El cliente indicado no existe.");

            if (await _clienteRepository.TieneVentasAsync(id))
                throw new InvalidOperationException("No se puede eliminar el cliente porque ya aparece en una venta.");

            await _clienteRepository.DeleteAsync(cliente);
        }

        private static void ValidarCliente(Cliente cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new ArgumentException("El nombre del cliente es obligatorio.");
            if (cliente.Nombre.Trim().Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");
            if (string.IsNullOrWhiteSpace(cliente.CedulaRnc))
                throw new ArgumentException("La cédula o RNC es obligatorio.");
            if (string.IsNullOrWhiteSpace(cliente.Telefono))
                throw new ArgumentException("El teléfono es obligatorio.");
            if (string.IsNullOrWhiteSpace(cliente.Correo))
                throw new ArgumentException("El correo es obligatorio.");
        }

        private static void Normalizar(Cliente cliente)
        {
            cliente.Nombre = cliente.Nombre.Trim();
            cliente.CedulaRnc = cliente.CedulaRnc.Trim();
            cliente.Telefono = cliente.Telefono.Trim();
            cliente.Correo = cliente.Correo.Trim();
        }

        private static void ValidarId(int id)
        {
            if (id <= 0) throw new ArgumentException("El identificador debe ser mayor que cero.");
        }
    }
}
