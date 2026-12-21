using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Data;
using WheelsSystem.Models;

namespace WheelsSystem.Pages
{
    public class RentModel : PageModel
    {
        private readonly BicicletaDbContext _context;
        private readonly SistemaAluguel _sistemaAluguel;

        public RentModel(BicicletaDbContext context, SistemaAluguel sistemaAluguel)
        {
            _context = context;
            _sistemaAluguel = sistemaAluguel;
        }

        public Bicicleta Bicicleta { get; set; }

        [BindProperty]
        public int DiasSelecionados { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Informe seu nome para continuar.")]
        public string NomeCliente { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Bicicleta = await _context.Bicicletas.FirstOrDefaultAsync(b => b.Id == id);

            if (Bicicleta == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            Bicicleta = await _context.Bicicletas.FindAsync(id);

            if (Bicicleta == null)
            {
                return NotFound();
            }

            var opcoesValidas = new[] { 1, 3, 7, 15 };

            if (!opcoesValidas.Contains(DiasSelecionados))
            {
                ModelState.AddModelError(string.Empty, "Selecione uma opção válida de aluguel.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            bool sucesso = await _sistemaAluguel.IniciarAluguel(id, DiasSelecionados, NomeCliente);

            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, "Desculpe, esta bicicleta não está mais disponível.");
                return Page();
            }

            return RedirectToPage("/History");
        }
    }
}
