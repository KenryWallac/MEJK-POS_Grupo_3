using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.MVC.ViewModels;

namespace PuntoVenta.MVC.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        // GET: Clientes
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var clientes = await _clienteService.ObtenerTodosAsync();
            return View(clientes);
        }

        // GET: Clientes/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var cliente = await _clienteService.ObtenerPorIdAsync(id);
            if (cliente is null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // GET: Clientes/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ClienteViewModel());
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteViewModel clienteViewModel)
        {
            
            if (!ModelState.IsValid)
            {
                return View(clienteViewModel);
            }

            try
            {
                var cliente = new Cliente
                {
                    Nombre = clienteViewModel.Nombre,
                    CedulaRnc = clienteViewModel.CedulaRnc,
                    Telefono = clienteViewModel.Telefono,
                    Correo = clienteViewModel.Correo

                };

                await _clienteService.CrearAsync(cliente);
                TempData["Exito"] = "Cliente registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al registrar el cliente.");
            }

            return View(clienteViewModel);
        }

        // GET: Clientes/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var cliente = await _clienteService.ObtenerPorIdAsync(id);
            if (cliente is null)
            {
                return NotFound();
            }

            var clienteViewModel = new ClienteViewModel
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                CedulaRnc = cliente.CedulaRnc,
                Telefono = cliente.Telefono,
                Correo = cliente.Correo 
            };

            return View(clienteViewModel);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteViewModel clienteViewModel)
        {
            if (id != clienteViewModel.Id)
            {
                return BadRequest();
            }
                        
            if (!ModelState.IsValid)
            {
                return View(clienteViewModel);
            }

            try
            {
                var cliente = new Cliente
                {
                    Id = clienteViewModel.Id,
                    Nombre = clienteViewModel.Nombre,
                    CedulaRnc = clienteViewModel.CedulaRnc,
                    Telefono = clienteViewModel.Telefono,
                    Correo = clienteViewModel.Correo
                };

                await _clienteService.ActualizarAsync(cliente);
                TempData["Exito"] = "Cliente actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el cliente.");
            }

            return View(clienteViewModel);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var cliente = await _clienteService.ObtenerPorIdAsync(id);
            if (cliente is null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _clienteService.EliminarAsync(id);
                TempData["Exito"] = "Cliente eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se puede eliminar el cliente porque ya aparece en una venta.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
