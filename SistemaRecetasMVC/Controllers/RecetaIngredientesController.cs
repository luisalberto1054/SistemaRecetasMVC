using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaRecetasMVC.Data;
using SistemaRecetasMVC.Models;

namespace SistemaRecetasMVC.Controllers;

public class RecetaIngredientesController : Controller
{
    private readonly AppDbContext _context;
    public RecetaIngredientesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.RecetaIngredientes.AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.RecetaIngredientes.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        ViewData["Recetas"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Recetas, "RecetaId", "Nombre"); ViewData["Ingredientes"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Ingredientes, "IngredienteId", "Nombre");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecetaIngrediente model)
    {
        if (!ModelState.IsValid) { ViewData["Recetas"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Recetas, "RecetaId", "Nombre"); ViewData["Ingredientes"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Ingredientes, "IngredienteId", "Nombre"); return View(model); }

        _context.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.RecetaIngredientes.FindAsync(id);
        if (item == null) return NotFound();
        ViewData["Recetas"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Recetas, "RecetaId", "Nombre"); ViewData["Ingredientes"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Ingredientes, "IngredienteId", "Nombre");
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecetaIngrediente model)
    {
        if (id != GetId(model)) return NotFound();
        if (!ModelState.IsValid) { ViewData["Recetas"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Recetas, "RecetaId", "Nombre"); ViewData["Ingredientes"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Ingredientes, "IngredienteId", "Nombre"); return View(model); }

        try
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.RecetaIngredientes.AnyAsync(e => GetId(e) == id)) return NotFound();
            else throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.RecetaIngredientes.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.RecetaIngredientes.FindAsync(id);
        if (item != null)
        {
            _context.RecetaIngredientes.Remove(item);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private static int GetId(RecetaIngrediente e) => e.RecetaIngredienteId;
}
