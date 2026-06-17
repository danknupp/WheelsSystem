using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WheelsSystem.Models;
using Microsoft.EntityFrameworkCore;
using WheelsSystem.Data;

namespace WheelsSystem.Models
{
    public class SistemaAluguel
    {
        private readonly BicicletaDbContext _context;

        public SistemaAluguel(BicicletaDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IniciarAluguel(int bicicletaId, int dias, string nomeCliente)
        {
            // Lógica para iniciar o aluguel
            var bicicleta = await _context.Bicicletas.FindAsync(bicicletaId);

            if (bicicleta == null || bicicleta.Status != "Disponível")
            {
                Console.WriteLine("A bicicleta não está disponível para aluguel.");
                return false;
            }

            var novoAluguel = new Aluguel
            {
                BicicletaId = bicicletaId,
                NomeCliente = nomeCliente,
                DataInicio = DateTime.Now,
                DataPrevistaDevolucao = DateTime.Now.AddDays(dias),
                ValorTotal = bicicleta.PrecoDiaria * dias
            };

            //bicicleta.Status = "Alugada";

            _context.Alugueis.Add(novoAluguel);
            await _context.SaveChangesAsync();

            return true;
        }

        public void CalcularValorTotal(Aluguel aluguel)
        {
            // Lógica para calcular o valor total do aluguel
            int dias = (aluguel.DataRealDevolucao.Value.Date - aluguel.DataInicio.Date).Days;

            // Garantir que o número de dias seja pelo menos 1
            if (dias < 1)
            {
                dias = 1;
            }

            decimal valorBase = dias * aluguel.Bicicleta.PrecoDiaria;
            decimal multa = 0;
            decimal multaFixa = 50; // Valor fixo da multa por atraso

            if (aluguel.DataRealDevolucao.Value.Date > aluguel.DataPrevistaDevolucao.Date)
            {
                multa = multaFixa;
            }

            aluguel.MultaAplicada = multa;
            aluguel.ValorTotal = valorBase + multa;

            //return aluguel.ValorTotal;
        }

        public async Task<bool> FinalizarAluguel(int aluguelId)
        {
            // Lógica para finalizar o aluguel, calcular multa e valor total
            var aluguel = await _context.Alugueis
                .Include(a => a.Bicicleta)
                .FirstOrDefaultAsync(a => a.Id == aluguelId);

            if (aluguel == null || aluguel.DataRealDevolucao.HasValue)
            {
                Console.WriteLine("Aluguel não encontrado ou já finalizado.");
                return false;
            }

            aluguel.DataRealDevolucao = DateTime.Now;

            CalcularValorTotal(aluguel);

            aluguel.Bicicleta.Status = "Disponível";

            await _context.SaveChangesAsync();

            return true;
        }
    }
}