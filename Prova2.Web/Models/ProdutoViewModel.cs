
using System.ComponentModel.DataAnnotations;

namespace Prova2.Web.Models
{
    public class ProdutoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome.")]
        public string Nome { get; set; } = string.Empty;

        [Range(0.01, 999999999, ErrorMessage = "O preço deve ser maior que zero.")]
        public float Preco { get; set; }

        public bool Status { get; set; } = true;

        public int IdUsuarioCadastro { get; set; }
        public string NomeUsuarioCadastro { get; set; } = string.Empty;

        public int IdUsuarioUpdate { get; set; }
        public string NomeUsuarioUpdate { get; set; } = string.Empty;
    }
}