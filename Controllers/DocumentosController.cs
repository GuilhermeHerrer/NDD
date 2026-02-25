using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using NDD.Data;
using NDD.Models;

namespace NDD.Controllers
{
    public class DocumentosController : Controller
    {
        private readonly AppDbContext _context;
        public DocumentosController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var temporarios = await _context.Temporarios.ToListAsync();
            var definitivos = await _context.Definitivos.ToListAsync();

            var documentos = (temporarios.AsEnumerable(), definitivos.AsEnumerable());

            return View(documentos);
        }
        public async Task<IActionResult> CriarDocumento() => View();

        [HttpPost]
        public async Task<IActionResult> Criar(string TipoDocRadio, string Nome, string Caminho, TipoDoc TipoDocumento, int? TempoArmazenamento, TipoArquivo? TipoArquivo)
        {
            Documento novoDocumento;
            if (TipoDocRadio == "Temporario")
            {
                novoDocumento = new DocumentoTemp
                {
                    Nome = Nome,
                    Caminho = Caminho,
                    DataCriacao = DateOnly.FromDateTime(DateTime.Now),
                    TipoDocumento = TipoDocumento,
                    TempoArmazenamento = TempoArmazenamento ?? 0
                };
            }
            else
            {
                novoDocumento = new DocumentoDef
                {
                    Nome = Nome,
                    Caminho = Caminho,
                    DataCriacao = DateOnly.FromDateTime(DateTime.Now),
                    TipoDocumento = TipoDocumento,
                    TipoArquivo = TipoArquivo ?? Models.TipoArquivo.PDF
                };
            }

            _context.Add(novoDocumento);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditarTemp(int id)
        {
            var temporario = await _context.Temporarios.FindAsync(id);
            if (temporario == null) return NotFound();
            return View(temporario);
        }

        [HttpPost]
        public async Task<IActionResult> EditarTemp(int id, Models.DocumentoTemp documentoTemp)
        {
            if (id != documentoTemp.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(documentoTemp);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(documentoTemp);
        }

        public async Task<IActionResult> EditarDef(int id)
        {
            var definitivo = await _context.Definitivos.FindAsync(id);
            if (definitivo == null) return NotFound();
            return View(definitivo);
        }

        [HttpPost]
        public async Task<IActionResult> EditarDef(int id, Models.DocumentoDef documentoDef)
        {
            if (id != documentoDef.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(documentoDef);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(documentoDef);
        }

        public async Task<IActionResult> Delete(int id, string tipo)
        {
            if (tipo == "Temporario")
            {
                var temporario = await _context.Temporarios.FindAsync(id);
                return View(temporario);
            }
            var definitivo = await _context.Definitivos.FindAsync(id);
            return View(definitivo);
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
            if (tipo == "Temporario")
            {
                var temporario = await _context.Temporarios.FindAsync(id);
                if (temporario != null)
                {
                    _context.Temporarios.Remove(temporario);
                }
            }
            else if (tipo == "Definitivo")
            {
                var definitivo = await _context.Definitivos.FindAsync(id);
                if (definitivo != null)
                {
                    _context.Definitivos.Remove(definitivo);
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
