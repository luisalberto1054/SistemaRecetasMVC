using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaRecetasMVC.Data;
using SistemaRecetasMVC.Models;

namespace SistemaRecetasMVC.Controllers;

public class RecetasController : Controller
{
    private readonly AppDbContext _context;
    public RecetasController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.Recetas.AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Recetas.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        ViewData["Categorias"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categorias, "CategoriaId", "Nombre"); ViewData["Usuarios"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Usuarios, "UsuarioId", "Email");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Receta model)
    {
        if (!ModelState.IsValid) { ViewData["Categorias"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categorias, "CategoriaId", "Nombre"); ViewData["Usuarios"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Usuarios, "UsuarioId", "Email"); return View(model); }

        _context.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Recetas.FindAsync(id);
        if (item == null) return NotFound();
        ViewData["Categorias"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categorias, "CategoriaId", "Nombre"); ViewData["Usuarios"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Usuarios, "UsuarioId", "Email");
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Receta model)
    {
        if (id != GetId(model)) return NotFound();
        if (!ModelState.IsValid) { ViewData["Categorias"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categorias, "CategoriaId", "Nombre"); ViewData["Usuarios"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Usuarios, "UsuarioId", "Email"); return View(model); }

        try
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Recetas.AnyAsync(e => GetId(e) == id)) return NotFound();
            else throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Recetas.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Recetas.FindAsync(id);
        if (item != null)
        {
            _context.Recetas.Remove(item);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private static int GetId(Receta e) => e.RecetaId;
}
