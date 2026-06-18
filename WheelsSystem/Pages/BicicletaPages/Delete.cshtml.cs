using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Models;
using WheelsSystem.Data;

namespace WheelsSystem.Pages.BicicletaPages;

public class DeleteModel : PageModel
{
    private readonly BicicletaDbContext _context;

    public DeleteModel(BicicletaDbContext context)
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
        else
        {
            Bicicleta = bicicleta;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var bicicleta = await _context.Bicicletas.FindAsync(id);
        if (bicicleta != null)
        {
            Bicicleta = bicicleta;
            _context.Bicicletas.Remove(Bicicleta);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
