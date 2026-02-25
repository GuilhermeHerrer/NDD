using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NDD.Data;
using NDD.Models;

namespace NDD.Controllers
{
    public class EntidadesController : Controller
    {
        private readonly AppDbContext _context;
        public EntidadesController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var terceiroSetores = await _context.TerceirosSetores.ToListAsync();
            var empresas = await _context.Empresas.ToListAsync();

            var entidades = (empresas.AsEnumerable(), terceiroSetores.AsEnumerable());

            return View(entidades);
        }
        public IActionResult CriarTerceiroSetor() => View();

        [HttpPost]
        public async Task<IActionResult> CriarTerceiroSetor(Models.TerceiroSetor terceiroSetor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(terceiroSetor);
        }

        public IActionResult CriarEmpresa() => View();

        [HttpPost]
        public async Task<IActionResult> CriarEmpresa(Models.Empresa empresa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(empresa);
        }

        public async Task<IActionResult> EditarTerceiroSetor(int id)
        {
            var terceiroSetor = await _context.TerceirosSetores.FindAsync(id);
            if (terceiroSetor == null) return NotFound();
            return View(terceiroSetor);
        }

        [HttpPost]
        public async Task<IActionResult> EditarTerceiroSetor(int id, Models.TerceiroSetor terceiroSetor)
        {
            if (id != terceiroSetor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(terceiroSetor);
        }

        public async Task<IActionResult> EditarEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null) return NotFound();
            return View(empresa);
        }

        [HttpPost]
        public async Task<IActionResult> EditarEmpresa(int id, Models.Empresa empresa)
        {
            if (id != empresa.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(empresa);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(empresa);
        }

        public async Task<IActionResult> Delete(int id, string tipo)
        {
            if (tipo == "TerceiroSetor")
            {
                var terceiroSetor = await _context.TerceirosSetores.FindAsync(id);
                return View(terceiroSetor);
            }
            var empresa = await _context.Empresas.FindAsync(id);
            return View(empresa);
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
            if (tipo == "TerceiroSetor")
            {
                var terceiroSetor = await _context.TerceirosSetores.FindAsync(id);
                if (terceiroSetor != null)
                {
                    _context.TerceirosSetores.Remove(terceiroSetor);
                }
            }
            else if (tipo == "Empresa")
            {
                var empresa = await _context.Empresas.FindAsync(id);
                if (empresa != null)
                {
                    _context.Empresas.Remove(empresa);
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
