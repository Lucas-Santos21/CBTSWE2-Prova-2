using System.ComponentModel.DataAnnotations;

namespace Prova2.API.Models
{
    public class UsuarioRequest
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "A senha deve possuir entre 8 e 100 caracteres.")]
        public string Senha { get; set; } = string.Empty;

        public bool Status { get; set; } = true;
    }
}