
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Prova2.Web.Models;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

namespace Prova2.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Produtos");
            }

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            HttpClient cliente = _httpClientFactory.CreateClient("API");

            HttpResponseMessage resposta = await cliente.PostAsJsonAsync(
                "api/v1/Auth/Login",
                model
            );

            if (!resposta.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Nome ou senha inválidos, ou usuário inativo."
                );

                return View(model);
            }

            JsonDocument resultado = await JsonDocument.ParseAsync(
                await resposta.Content.ReadAsStreamAsync()
            );

            string token = resultado.RootElement
                .GetProperty("token").GetString()!;

            JsonElement usuario = resultado.RootElement
                .GetProperty("usuario");

            string id = usuario.GetProperty("id").ToString();
            string nome = usuario.GetProperty("nome").GetString()!;

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, id),
                new Claim(ClaimTypes.Name, nome),
                new Claim("AccessToken", token)
            };

            ClaimsIdentity identidade = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            ClaimsPrincipal principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            return RedirectToAction("Index", "Produtos");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login");
        }
    }
}