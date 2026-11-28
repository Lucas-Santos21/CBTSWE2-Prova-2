
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prova2.Web.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;

namespace Prova2.Web.Controllers
{
    [Authorize]
    public class ProdutosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProdutosController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient CriarCliente()
        {
            HttpClient cliente = _httpClientFactory.CreateClient("API");

            string? token = User.FindFirst("AccessToken")?.Value;

            cliente.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return cliente;
        }

        // GET: Produtos
        public async Task<IActionResult> Index()
        {
            HttpClient cliente = CriarCliente();

            HttpResponseMessage resposta = await cliente.GetAsync(
                "api/v1/Produtos"
            );

            if (!resposta.IsSuccessStatusCode)
            {
                return View(new List<ProdutoViewModel>());
            }

            List<ProdutoViewModel> produtos =
                await resposta.Content.ReadFromJsonAsync<List<ProdutoViewModel>>()
                ?? new List<ProdutoViewModel>();

            return View(produtos);
        }

        // GET: Produtos/Criar
        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        // POST: Produtos/Criar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(ProdutoViewModel produto)
        {
            if (!ModelState.IsValid)
            {
                return View(produto);
            }

            HttpClient cliente = CriarCliente();

            HttpResponseMessage resposta = await cliente.PostAsJsonAsync(
                "api/v1/Produtos",
                produto
            );

            if (!resposta.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Não foi possível cadastrar o produto.");
                return View(produto);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Produtos/Editar/5
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            HttpClient cliente = CriarCliente();

            HttpResponseMessage resposta = await cliente.GetAsync(
                $"api/v1/Produtos/{id}"
            );

            if (!resposta.IsSuccessStatusCode)
            {
                return NotFound();
            }

            ProdutoViewModel? produto =
                await resposta.Content.ReadFromJsonAsync<ProdutoViewModel>();

            if (produto == null)
            {
                return NotFound();
            }

            return View(produto);
        }

        // POST: Produtos/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id,
            ProdutoViewModel produto)
        {
            if (id != produto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(produto);
            }

            HttpClient cliente = CriarCliente();

            HttpResponseMessage resposta = await cliente.PutAsJsonAsync(
                $"api/v1/Produtos/{id}",
                produto
            );

            if (!resposta.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Não foi possível atualizar o produto.");
                return View(produto);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Produtos/Excluir/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            HttpClient cliente = CriarCliente();

            HttpResponseMessage resposta = await cliente.DeleteAsync(
                $"api/v1/Produtos/{id}"
            );

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] = "Não foi possível excluir o produto.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}