using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parcial_Pogramacion.Data;
using Parcial_Pogramacion.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;

namespace Parcial_Pogramacion.Controllers
{
    [Authorize]
    public class CursosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IDistributedCache _cache;

        public CursosController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IDistributedCache cache)
        {
            _context = context;
            _userManager = userManager;
            _cache = cache;
        }

        public async Task<IActionResult> Index(string nombre, int? minCreditos, int? maxCreditos, DateTime? inicio, DateTime? fin)
        {
            var cacheKey = "cursos_activos";

            string cached = null;

            try
            {
                cached = await _cache.GetStringAsync(cacheKey);
            }
            catch
            {
            }

            List<Curso> cursos;

            if (cached != null)
            {
                cursos = System.Text.Json.JsonSerializer.Deserialize<List<Curso>>(cached) ?? new List<Curso>();
            }
            else
            {
                cursos = await _context.Cursos.Where(c => c.Activo).ToListAsync();

                try
                {
                    await _cache.SetStringAsync(
                        cacheKey,
                        System.Text.Json.JsonSerializer.Serialize(cursos),
                        new DistributedCacheEntryOptions()
                            .SetAbsoluteExpiration(TimeSpan.FromSeconds(60))
                    );
                }
                catch
                {
                }
            }

            var query = cursos.AsQueryable();

            if (!string.IsNullOrEmpty(nombre))
                query = query.Where(c => c.Nombre.Contains(nombre));

            if (minCreditos.HasValue)
            {
                if (minCreditos < 0)
                    ModelState.AddModelError("", "Créditos no pueden ser negativos");

                query = query.Where(c => c.Creditos >= minCreditos);
            }

            if (maxCreditos.HasValue)
                query = query.Where(c => c.Creditos <= maxCreditos);

            if (inicio.HasValue && fin.HasValue)
            {
                if (fin < inicio)
                    ModelState.AddModelError("", "Horario inválido");

                query = query.Where(c =>
                    c.HorarioInicio >= inicio &&
                    c.HorarioFin <= fin);
            }

            return View(query.ToList());
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var curso = await _context.Cursos.FirstOrDefaultAsync(c => c.Id == id);

            if (curso == null)
                return NotFound();

            HttpContext.Session.SetString("UltimoCursoNombre", curso.Nombre);
            HttpContext.Session.SetString("UltimoCursoId", curso.Id.ToString());

            return View(curso);
        }

        [HttpPost]
        public async Task<IActionResult> Inscribirse(int id)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                TempData["Error"] = "Debe iniciar sesión";
                return RedirectToAction("Index");
            }

            var curso = await _context.Cursos.FirstOrDefaultAsync(c => c.Id == id);

            if (curso == null)
                return NotFound();

            var inscritos = await _context.Matriculas
                .CountAsync(m => m.CursoId == id && m.Estado != EstadoMatricula.Cancelada);

            if (inscritos >= curso.CupoMaximo)
            {
                TempData["Error"] = "Cupo máximo alcanzado";
                return RedirectToAction("Detalle", new { id });
            }

            var yaExiste = await _context.Matriculas
                .AnyAsync(m => m.CursoId == id && m.UsuarioId == usuario.Id);

            if (yaExiste)
            {
                TempData["Error"] = "Ya estás matriculado en este curso";
                return RedirectToAction("Detalle", new { id });
            }

            var misCursos = await _context.Matriculas
                .Where(m => m.UsuarioId == usuario.Id && m.Estado != EstadoMatricula.Cancelada)
                .Include(m => m.Curso)
                .ToListAsync();

            bool conflicto = misCursos.Any(m =>
                curso.HorarioInicio < m.Curso.HorarioFin &&
                curso.HorarioFin > m.Curso.HorarioInicio);

            if (conflicto)
            {
                TempData["Error"] = "Tienes conflicto de horario";
                return RedirectToAction("Detalle", new { id });
            }

            var matricula = new Matricula
            {
                CursoId = id,
                UsuarioId = usuario.Id,
                FechaRegistro = DateTime.Now,
                Estado = EstadoMatricula.Pendiente
            };

            _context.Matriculas.Add(matricula);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Inscripción realizada correctamente";
            return RedirectToAction("Detalle", new { id });
        }
    }
}