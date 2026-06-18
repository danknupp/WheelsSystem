using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Models;
using WheelsSystem.Data;

namespace WheelsSystem.Pages.BicicletaPages;

public class EditModel : PageModel
{
    private readonly BicicletaDbContext _context;

    public EditModel(BicicletaDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Bicicleta Bicicleta { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var bicicleta = await _context.Bicicletas.FirstOrDefaultAsync(m => m.Id == id);
        if (bicicleta is null)
        {
            return NotFound();
        }
        Bicicleta = bicicleta;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Bicicleta).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BicicletaExists(Bicicleta.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool BicicletaExists(int id)
    {
        return _context.Bicicletas.Any(e => e.Id == id);
    }
}
