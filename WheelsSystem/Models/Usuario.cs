namespace WheelsSystem.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Perfil { get; set; }

        //public void CadastrarCliente(Cliente cliente)
        //{
        //    Console.WriteLine($"Cliente {cliente.Nome} cadastrado com sucesso!");
        //}

        //public void GerenciarBicicleta(Bicicleta bicicleta)
        //{
        //    Console.WriteLine($"Gerenciando bicicleta: {bicicleta.Modelo}");
        //}
    }
}
