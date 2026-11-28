using Microsoft.AspNetCore.Identity;

namespace Prova2.API.Models
{
    public static class SenhaHelper
    {
        private static readonly PasswordHasher<Usuario> _passwordHasher = new();

        public static string GerarHash(Usuario usuario, string senha)
        {
            return _passwordHasher.HashPassword(usuario, senha);
        }

        public static bool VerificarSenha(Usuario usuario, string senha)
        {
            PasswordVerificationResult resultado =
                _passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.Senha,
                    senha
                );

            return resultado != PasswordVerificationResult.Failed;
        }
    }
}