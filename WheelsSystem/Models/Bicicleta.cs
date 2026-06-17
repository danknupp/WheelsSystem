namespace WheelsSystem.Models
{
    public class Bicicleta
    {
        public int Id { get; set; }
        public string Modelo { get; set; }
        public decimal PrecoDiaria { get; set; }
        public string Status { get; set; }
        public string ImagemUri { get; set; }
        public string Descricao { get; set; }
    }
}
