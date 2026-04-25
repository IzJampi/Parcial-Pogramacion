using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parcial_Pogramacion.Data;
using Parcial_Pogramacion.Models;
using Microsoft.Extensions.Caching.Distributed;

namespace Parcial_Pogramacion.Controllers
{
    [Authorize(Roles = "Coordinador")]
    public class CoordinadorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IDistributedCache _cache;

        public CoordinadorController(ApplicationDbContext context, IDistributedCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            var cursos = await _context.Cursos.ToListAsync();
            return View(cursos);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Curso curso)
        {
            if (!ModelState.IsValid)
                return View(curso);

            curso.Activo = true;

            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();

            await _cache.RemoveAsync("cursos_activos");

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null) return NotFound();

            return View(curso);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Curso curso)
        {
            if (!ModelState.IsValid)
                return View(curso);

            _context.Update(curso);
            await _context.SaveChangesAsync();

            await _cache.RemoveAsync("cursos_activos");

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Desactivar(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null) return NotFound();

            curso.Activo = false;
            await _context.SaveChangesAsync();

            await _cache.RemoveAsync("cursos_activos");

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Matriculas(int id)
        {
            var lista = await _context.Matriculas
                .Include(m => m.Curso)
                .Where(m => m.CursoId == id)
                .ToListAsync();

            return View(lista);
        }

        public async Task<IActionResult> Confirmar(int id)
        {
            var m = await _context.Matriculas.FindAsync(id);
            if (m == null) return NotFound();

            m.Estado = EstadoMatricula.Confirmada;
            await _context.SaveChangesAsync();

            return RedirectToAction("Matriculas", new { id = m.CursoId });
        }

        public async Task<IActionResult> Cancelar(int id)
        {
            var m = await _context.Matriculas.FindAsync(id);
            if (m == null) return NotFound();

            m.Estado = EstadoMatricula.Cancelada;
            await _context.SaveChangesAsync();

            return RedirectToAction("Matriculas", new { id = m.CursoId });
        }
    }
}