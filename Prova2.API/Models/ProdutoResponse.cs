namespace Prova2.API.Models
{
    public class ProdutoResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public float Preco { get; set; }
        public bool Status { get; set; }

        public int IdUsuarioCadastro { get; set; }
        public string NomeUsuarioCadastro { get; set; } = string.Empty;

        public int IdUsuarioUpdate { get; set; }
        public string NomeUsuarioUpdate { get; set; } = string.Empty;
    }
}