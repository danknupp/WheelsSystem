using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Models;
using WheelsSystem.Data;

namespace WheelsSystem.Pages.BicicletaPages;

public class DetailsModel : PageModel
{
    private readonly BicicletaDbContext _context;
    public DetailsModel(BicicletaDbContext context)
    {
        _context = context;
    }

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
}
