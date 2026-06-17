namespace WheelsSystem.Models
{
    public class Aluguel
    {
        public int Id { get; set; }

        //public Cliente Cliente { get; set; }
        public string NomeCliente { get; set; }

        public int BicicletaId { get; set; }
        public Bicicleta Bicicleta { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime DataPrevistaDevolucao { get; set; }
        public DateTime? DataRealDevolucao { get; set; }
        public decimal MultaAplicada { get; set; }
        public decimal ValorTotal { get; set; }
    }
}
