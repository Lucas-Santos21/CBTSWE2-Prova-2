using System.ComponentModel.DataAnnotations;

namespace Prova2.Web.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe o nome.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha.")]
        public string Senha { get; set; } = string.Empty;
    }
}