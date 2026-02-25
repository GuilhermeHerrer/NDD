using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NDD.Data;
using NDD.Models;

namespace NDD.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        public UsuariosController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes.ToListAsync();
            var gestores = await _context.Gestores.ToListAsync();

            var usuarios = (clientes.AsEnumerable(), gestores.AsEnumerable());

            return View(usuarios);
        }
        public IActionResult CriarCliente() => View();

        [HttpPost]
        public async Task<IActionResult> CriarCliente(Models.Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(cliente);
        }

        public IActionResult CriarGestor() => View();

        [HttpPost]
        public async Task<IActionResult> CriarGestor(Models.Gestor gestor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gestor);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(gestor);
        }

        public async Task<IActionResult> EditarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        [HttpPost]
        public async Task<IActionResult> EditarCliente(int id, Models.Cliente cliente)
        {
            if (id != cliente.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(cliente);
        }

        public async Task<IActionResult> EditarGestor(int id)
        {
            var gestor = await _context.Gestores.FindAsync(id);
            if (gestor == null) return NotFound();
            return View(gestor);
        }

        [HttpPost]
        public async Task<IActionResult> EditarGestor(int id, Models.Gestor gestor)
        {
            if (id != gestor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(gestor);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(gestor);
        }

        public async Task<IActionResult> Delete(int id, string tipo)
        {
            if (tipo == "Cliente")
            {
                var cliente = await _context.Clientes.FindAsync(id);
                return View(cliente);
            }
            var gestor = await _context.Gestores.FindAsync(id);
            return View(gestor);
        }

        /*public async Task<IActionResult> DeletarUsuario(int id)
        {
            var usuario = await _context.Set<Usuario>().FindAsync(id);
            return View(usuario);

        public async Task<IActionResult> DeletarUsuario(int id)
        {
            var usuario = await _context.Set<Usuario>().FindAsync(id);
            _context.Remove(usuario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }*/

        [HttpPost, ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmed(int id, string tipo)
        {
            if (tipo == "Cliente")
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente != null)
                {
                    _context.Clientes.Remove(cliente);
                }
            }else if (tipo == "Gestor") { 
                var gestor = await _context.Gestores.FindAsync(id);
                if (gestor != null)
                {
                    _context.Gestores.Remove(gestor);
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
