using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Prova2.API.Data;
using Prova2.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Prova2.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtConfiguracao _jwtConfiguracao;

        public AuthController(
            AppDbContext context,
            JwtConfiguracao jwtConfiguracao)
        {
            _context = context;
            _jwtConfiguracao = jwtConfiguracao;
        }

        // POST: api/v1/Auth/Login
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Nome == request.Nome);

            if (usuario == null || !usuario.Status)
            {
                return Unauthorized("Usuário ou senha inválidos.");
            }

            bool senhaValida = SenhaHelper.VerificarSenha(
                usuario,
                request.Senha
            );

            if (!senhaValida)
            {
                return Unauthorized("Usuário ou senha inválidos.");
            }

            List<Claim> claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()
                ),
                new Claim(
                    ClaimTypes.Name,
                    usuario.Nome
                )
            };

            SymmetricSecurityKey chave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtConfiguracao.SecretKey)
            );

            SigningCredentials credenciais = new SigningCredentials(
                chave,
                SecurityAlgorithms.HmacSha256
            );

            DateTime expiracao = DateTime.UtcNow.AddMinutes(
                _jwtConfiguracao.ExpirationMinutes
            );

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _jwtConfiguracao.Issuer,
                audience: _jwtConfiguracao.Audience,
                claims: claims,
                expires: expiracao,
                signingCredentials: credenciais
            );

            string tokenGerado = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(new
            {
                token = tokenGerado,
                expiracao = expiracao,
                usuario = new
                {
                    id = usuario.Id,
                    nome = usuario.Nome
                }
            });
        }
    }
}