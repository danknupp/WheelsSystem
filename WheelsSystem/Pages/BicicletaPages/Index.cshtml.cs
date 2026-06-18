using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Models;
using WheelsSystem.Data;

namespace WheelsSystem.Pages.BicicletaPages;

public class IndexModel : PageModel
{
    private readonly BicicletaDbContext _context;

    public IndexModel(BicicletaDbContext context)
    {
        _context = context;
    }

    public IList<Bicicleta> Bicicleta { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Bicicleta = await _context.Bicicletas.ToListAsync();
    }
}
