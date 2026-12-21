using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Data;
using WheelsSystem.Models;

namespace WheelsSystem.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly BicicletaDbContext _context;

        public DetailsModel(BicicletaDbContext context)
        {
            _context = context;
        }

        public Bicicleta Bicicleta { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Bicicleta = await _context.Bicicletas.FirstOrDefaultAsync(b => b.Id == id);

            if (Bicicleta == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
