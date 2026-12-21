using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WheelsSystem.Models;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Data;

namespace WheelsSystem.Pages
{
    public class IndexModel : PageModel
    {
        private readonly BicicletaDbContext _context;

        public IndexModel(BicicletaDbContext context)
        {
            _context = context;
        }

        public IList<Bicicleta> Bicicletas { get; set; } = new List<Bicicleta>();

        public async Task OnGetAsync()
        {
            Bicicletas = await _context.Bicicletas.ToListAsync();
        }
    }
}
