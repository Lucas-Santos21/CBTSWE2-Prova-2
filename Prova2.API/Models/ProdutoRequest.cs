using System.ComponentModel.DataAnnotations;

namespace Prova2.API.Models
{
    public class ProdutoRequest
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Range(0.01, 999999999,
            ErrorMessage = "O preço deve ser maior que zero.")]
        public float Preco { get; set; }

        public bool Status { get; set; } = true;
    }
}