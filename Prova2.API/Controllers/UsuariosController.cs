using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prova2.API.Data;
using Prova2.API.Models;

namespace Prova2.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/Usuarios
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Usuario> usuarios = await _context.Usuarios
                .ToListAsync();

            List<UsuarioResponse> resposta = usuarios.Select(usuario =>
                new UsuarioResponse
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Status = usuario.Status
                }).ToList();

            return Ok(resposta);
        }

        // GET: api/v1/Usuarios/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound("Usuário não encontrado.");
            }

            UsuarioResponse resposta = new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Status = usuario.Status
            };

            return Ok(resposta);
        }

        // POST: api/v1/Usuarios
        [HttpPost]
        public async Task<IActionResult> Cadastrar(
            [FromBody] UsuarioRequest request)
        {
            Usuario usuario = new Usuario
            {
                Nome = request.Nome,
                Status = request.Status
            };

            usuario.Senha = SenhaHelper.GerarHash(
                usuario,
                request.Senha
            );

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            UsuarioResponse resposta = new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Status = usuario.Status
            };

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = usuario.Id },
                resposta
            );
        }

        // PUT: api/v1/Usuarios/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id,
            [FromBody] UsuarioAtualizarRequest request)
        {
            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound("Usuário não encontrado.");
            }

            usuario.Nome = request.Nome;
            usuario.Status = request.Status;

            // Só altera a senha se uma nova senha for informada.
            if (!string.IsNullOrWhiteSpace(request.Senha))
            {
                if (request.Senha.Length < 8)
                {
                    return BadRequest("A nova senha deve possuir pelo menos 8 caracteres.");
                }

                usuario.Senha = SenhaHelper.GerarHash(usuario, request.Senha);
            }

            await _context.SaveChangesAsync();

            UsuarioResponse resposta = new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Status = usuario.Status
            };

            return Ok(resposta);
        }

        // DELETE: api/v1/Usuarios/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound("Usuário não encontrado.");
            }

            _context.Usuarios.Remove(usuario);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "Não é possível excluir este usuário, pois existem produtos vinculados a ele."
                );
            }

            return NoContent();
        }
    }
}