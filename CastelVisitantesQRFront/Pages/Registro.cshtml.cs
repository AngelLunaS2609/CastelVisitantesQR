using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace CastelVisitantesQRFront.Pages
{
    public class RegistroModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public RegistroModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty]
        public Visitante visitante { get; set; }
        public bool RegistroExitoso { get; set; }
        public string Mensaje { get; set; }
        public string CodigoGenerado { get; set; }


        public async Task<IActionResult> OnPostAsync()
        {
            var client = _clientFactory.CreateClient("ApiClient");

            var json = JsonSerializer.Serialize(visitante);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/v1/visitas", content);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(responseBody);

                Mensaje = jsonDoc.RootElement.GetProperty("message").GetString();
                CodigoGenerado = jsonDoc.RootElement.GetProperty("code").GetString();
                RegistroExitoso = true;

            }

            ModelState.AddModelError(string.Empty, "Error al registrar");
            return Page();
        }

        public class Visitante
        {
            public string Name { get; set; }
            public string LastName { get; set; }
            public string Place { get; set; }
            public string Email { get; set; }
        }

    }
}
