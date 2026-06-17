using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Data;
using WheelsSystem.Models;

namespace WheelsSystem.Pages
{
    public class HistoryModel : PageModel
    {
        private readonly BicicletaDbContext _context;

        public HistoryModel(BicicletaDbContext context)
        {
            _context = context;
        }

        public List<Aluguel> Alugueis { get; set; }

        public async Task OnGetAsync()
        {
            Alugueis = await _context.Alugueis
                .Include(a => a.Bicicleta)
                .ToListAsync();
        }

        //public void OnGet()
        //{
        //}
    }
}
