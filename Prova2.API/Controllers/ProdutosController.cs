using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prova2.API.Data;
using Prova2.API.Models;
using System.Security.Claims;

namespace Prova2.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/Produtos
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Produto> produtos = await _context.Produtos
                .Include(p => p.UsuarioCadastro)
                .Include(p => p.UsuarioUpdate)
                .ToListAsync();

            List<ProdutoResponse> resposta = produtos.Select(
                produto => ConverterParaResposta(produto)
            ).ToList();

            return Ok(resposta);
        }

        // GET: api/v1/Produtos/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            Produto? produto = await _context.Produtos
                .Include(p => p.UsuarioCadastro)
                .Include(p => p.UsuarioUpdate)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            ProdutoResponse resposta = ConverterParaResposta(produto);

            return Ok(resposta);
        }

        // POST: api/v1/Produtos
        [HttpPost]
        public async Task<IActionResult> Cadastrar(
            [FromBody] ProdutoRequest request)
        {
            string? idUsuario = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idUsuario, out int id))
            {
                return Unauthorized();
            }

            Produto produto = new Produto
            {
                Nome = request.Nome,
                Preco = request.Preco,
                Status = request.Status,
                IdUsuarioCadastro = id,
                IdUsuarioUpdate = id
            };

            _context.Produtos.Add(produto);

            await _context.SaveChangesAsync();

            Produto? produtoSalvo = await _context.Produtos
                .Include(p => p.UsuarioCadastro)
                .Include(p => p.UsuarioUpdate)
                .FirstOrDefaultAsync(p => p.Id == produto.Id);

            ProdutoResponse resposta = ConverterParaResposta(produtoSalvo!);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = produto.Id },
                resposta
            );
        }

        // PUT: api/v1/Produtos/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id,
            [FromBody] ProdutoRequest request)
        {
            Produto? produto = await _context.Produtos
                .FirstOrDefaultAsync(p => p.Id == id);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            string? idUsuario = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idUsuario, out int idUsuarioUpdate))
            {
                return Unauthorized();
            }

            produto.Nome = request.Nome;
            produto.Preco = request.Preco;
            produto.Status = request.Status;
            produto.IdUsuarioUpdate = idUsuarioUpdate;

            await _context.SaveChangesAsync();

            Produto? produtoAtualizado = await _context.Produtos
                .Include(p => p.UsuarioCadastro)
                .Include(p => p.UsuarioUpdate)
                .FirstOrDefaultAsync(p => p.Id == id);

            ProdutoResponse resposta = ConverterParaResposta(
                produtoAtualizado!
            );

            return Ok(resposta);
        }

        // DELETE: api/v1/Produtos/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            Produto? produto = await _context.Produtos
                .FirstOrDefaultAsync(p => p.Id == id);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            _context.Produtos.Remove(produto);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Converte Produto para ProdutoResponse
        private ProdutoResponse ConverterParaResposta(Produto produto)
        {
            return new ProdutoResponse
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco,
                Status = produto.Status,

                IdUsuarioCadastro = produto.IdUsuarioCadastro,
                NomeUsuarioCadastro = produto.UsuarioCadastro?.Nome ?? string.Empty,

                IdUsuarioUpdate = produto.IdUsuarioUpdate,
                NomeUsuarioUpdate = produto.UsuarioUpdate?.Nome ?? string.Empty
            };
        }
    }
}