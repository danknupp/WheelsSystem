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

        [BindProperty]
        public int DiasSelecionados { get; set; }

        public decimal ValorTotal { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Bicicleta = await _context.Bicicletas.FirstOrDefaultAsync(b => b.Id == id);

            if (Bicicleta == null)
            {
                return NotFound();
            }

            return Page();
        }

        //public async Task<IActionResult> OnPostAsync(int id)
        //{
        //    Bicicleta = await _context.Bicicletas.FirstOrDefaultAsync(b => b.Id == id);

        //    if (Bicicleta == null)
        //    {
        //        return NotFound();
        //    }

        //    var opcoesValidas = new[] { 1, 3, 7, 15 };

        //    if (!opcoesValidas.Contains(DiasSelecionados))
        //    {
        //        ModelState.AddModelError(string.Empty, "Selecione uma opção válida de aluguel.");
        //        return Page();
        //    }

        //    ValorTotal = Bicicleta.PrecoDiaria * DiasSelecionados;

        //    // Linhas comentadas para não alterar o banco durante os testes
        //    // Bicicleta.Status = "Alugada";
        //    // await _context.SaveChangesAsync();

        //    TempData["Mensagem"] = $"Aluguel realizado com sucesso! Total: R$ {ValorTotal}";
        //    return RedirectToPage("/Details", new { id = id });
        //}

        //public void OnGet()
        //{
        //}
    }
}
