namespace Prova2.API.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Senha { get; set; } = string.Empty;

        public bool Status { get; set; } = true;
    }
}