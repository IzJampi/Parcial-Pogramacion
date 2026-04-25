using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parcial_Pogramacion.Data;

namespace Parcial_Pogramacion.Controllers
{
public class CursosController : Controller
{
private readonly ApplicationDbContext _context;

    public CursosController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string nombre, int? minCreditos, int? maxCreditos, DateTime? inicio, DateTime? fin)
    {
        var query = _context.Cursos.AsQueryable();

        if (!string.IsNullOrEmpty(nombre))
        {
            query = query.Where(c => c.Nombre.Contains(nombre));
        }

        if (minCreditos.HasValue)
        {
            if (minCreditos < 0)
                ModelState.AddModelError("", "Créditos no pueden ser negativos");

            query = query.Where(c => c.Creditos >= minCreditos);
        }

        if (maxCreditos.HasValue)
        {
            query = query.Where(c => c.Creditos <= maxCreditos);
        }

        if (inicio.HasValue && fin.HasValue)
        {
            if (fin < inicio)
                ModelState.AddModelError("", "Horario inválido");

            query = query.Where(c =>
                c.HorarioInicio >= inicio &&
                c.HorarioFin <= fin);
        }

        var cursos = await query.ToListAsync();
        return View(cursos);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var curso = await _context.Cursos.FirstOrDefaultAsync(c => c.Id == id);

        if (curso == null)
            return NotFound();

        return View(curso);
    }
}


}
