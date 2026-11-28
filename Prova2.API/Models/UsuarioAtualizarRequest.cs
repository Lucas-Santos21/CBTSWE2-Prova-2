using System.ComponentModel.DataAnnotations;

namespace Prova2.API.Models
{
    public class UsuarioAtualizarRequest
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "A senha deve ter no máximo 100 caracteres.")]
        public string? Senha { get; set; }

        public bool Status { get; set; } = true;
    }
}