using Prova2.Desktop.Models;
using System.Net.Http.Json;

namespace Prova2.Desktop.Services
{
    public class UsuarioApiService
    {
        private readonly HttpClient _httpClient;

        public UsuarioApiService()
        {
            _httpClient = new HttpClient();

            // Confira a porta HTTPS do Prova2.API
            _httpClient.BaseAddress = new Uri("https://localhost:7065/");
        }

        public async Task<List<UsuarioViewModel>> Listar()
        {
            List<UsuarioViewModel>? usuarios =
                await _httpClient.GetFromJsonAsync<List<UsuarioViewModel>>(
                    "api/v1/Usuarios"
                );

            return usuarios ?? new List<UsuarioViewModel>();
        }

        public async Task<bool> Cadastrar(
            string nome,
            string senha,
            bool status)
        {
            HttpResponseMessage resposta = await _httpClient.PostAsJsonAsync(
                "api/v1/Usuarios",
                new
                {
                    nome,
                    senha,
                    status
                }
            );

            return resposta.IsSuccessStatusCode;
        }

        public async Task<bool> Atualizar(
            int id,
            string nome,
            string senha,
            bool status)
        {
            HttpResponseMessage resposta = await _httpClient.PutAsJsonAsync(
                $"api/v1/Usuarios/{id}",
                new
                {
                    nome,
                    senha,
                    status
                }
            );

            return resposta.IsSuccessStatusCode;
        }

        public async Task<bool> Excluir(int id)
        {
            HttpResponseMessage resposta = await _httpClient.DeleteAsync(
                $"api/v1/Usuarios/{id}"
            );

            return resposta.IsSuccessStatusCode;
        }
    }
}