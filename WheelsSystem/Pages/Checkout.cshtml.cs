using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WheelsSystem.Models;
using WheelsSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace WheelsSystem.Pages
{
    public class CheckoutModel : PageModel
    {
        private readonly BicicletaDbContext _context;
        private readonly SistemaAluguel _sistemaAluguel;

        public CheckoutModel(BicicletaDbContext context, SistemaAluguel sistemaAluguel)
        {
            _context = context;
            _sistemaAluguel = sistemaAluguel;
        }

        public Aluguel Aluguel { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            
            Aluguel = await _context.Alugueis
                .Include(a => a.Bicicleta)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (Aluguel == null || Aluguel.DataRealDevolucao.HasValue)
            {
                return RedirectToPage("/Historico");
            }

            // Minha lógica de simulação
            Aluguel.DataRealDevolucao = DateTime.Now; // Atribui a data atual
            _sistemaAluguel.CalcularValorTotal(Aluguel); // Calcula a multa e o total em memória

            return Page(); // Exibe a página com os dados calculados, mas SEM salvar no banco!
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            bool sucesso = await _sistemaAluguel.FinalizarAluguel(id);

            if (!sucesso)
            {
                return RedirectToPage("/History");
            }

            return RedirectToPage("/History");
        }

        //public void OnGet()
        //{
        //}
    }
}
