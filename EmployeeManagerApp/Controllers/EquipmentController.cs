using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers;

public class EquipmentController : Controller
{
    private readonly ApplicationDbContext _context;

    public EquipmentController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Equipment
    public async Task<IActionResult> Index()
    {
        var equipment = await _context.Equipment
            .AsNoTracking()
            .OrderBy(item => item.ItemName)
            .ToListAsync();

        return View(equipment);
    }

    // GET: Equipment/Create
    public IActionResult Create() => View();

    // POST: Equipment/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ItemName,Category,Price")] Equipment equipment)
    {
        if (!ModelState.IsValid)
            return View(equipment);

        _context.Equipment.Add(equipment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Equipment/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
            return NotFound();

        var equipment = await _context.Equipment.FindAsync(id.Value);
        if (equipment is null)
            return NotFound();

        return View(equipment);
    }

    // POST: Equipment/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ItemName,Category,Price")] Equipment input)
    {
        if (id != input.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(input);

        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment is null)
            return NotFound();

        // Update only editable fields on the tracked entity to avoid overposting.
        equipment.ItemName = input.ItemName;
        equipment.Category = input.Category;
        equipment.Price = input.Price;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Equipment.AnyAsync(item => item.Id == id))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Equipment/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
            return NotFound();

        var equipment = await _context.Equipment
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id.Value);

        if (equipment is null)
            return NotFound();

        return View(equipment);
    }

    // POST: Equipment/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment is not null)
        {
            _context.Equipment.Remove(equipment);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
