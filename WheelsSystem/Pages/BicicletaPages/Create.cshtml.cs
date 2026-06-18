using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Models;
using WheelsSystem.Data;

namespace WheelsSystem.Pages.BicicletaPages;

public class CreateModel : PageModel
{
    private readonly BicicletaDbContext _context;

    public CreateModel(BicicletaDbContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Bicicleta Bicicleta { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Bicicletas.Add(Bicicleta);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
