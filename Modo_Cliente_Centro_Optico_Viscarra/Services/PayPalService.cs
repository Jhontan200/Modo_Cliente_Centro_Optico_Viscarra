using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Modo_Cliente_Centro_Optico_Viscarra.Services
{
    public class PayPalService
    {
        // Credenciales Sandbox (Las de tu documento)
        private readonly string _clientId = "AbMH9lr2YyL8j4KzJG2UmJvtGVoMuIqxzV3mTA5fLCVI--nzzPIh7hnO3p1O5ar6yu-umtMiH6Ml5b33";
        private readonly string _secret = "EFupbJNI32QPpynGktlJfO-PH_wqTz_PZpN_HEkkXqqMyAMv9DXFd5pMd0wZ5n3fNtEEk9dvE-ohY_9Q";

        private readonly string _baseUrl = "https://api-m.sandbox.paypal.com";

        public async Task<string> GetAccessToken()
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            using (var client = new HttpClient())
            {
                var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_clientId}:{_secret}"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

                var requestData = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("grant_type", "client_credentials")
                };

                var response = await client.PostAsync($"{_baseUrl}/v1/oauth2/token", new FormUrlEncodedContent(requestData));
                var content = await response.Content.ReadAsStringAsync();

                var json = JObject.Parse(content);
                return json["access_token"].ToString();
            }
        }

        public async Task<string> CrearOrden(decimal monto, string descripcion, string moneda = "USD")
        {
            var token = await GetAccessToken();

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // ESTO OBTIENE EL PUERTO ACTUAL AUTOMÁTICAMENTE (Ej: https://localhost:44357)
                // Nota: En servicios, a veces es mejor pasar la base URL desde el controlador o usar un config.
                // Por ahora lo corregiremos manualmente para asegurar que funcione:
                string puertoCorrecto = "44357";

                var orderRequest = new
                {
                    intent = "CAPTURE",
                    purchase_units = new[]
                    {
                new {
                    description = descripcion,
                    amount = new {
                        currency_code = moneda,
                        value = monto.ToString("F2").Replace(",", ".")
                    }
                }
            },
                    application_context = new
                    {
                        // CAMBIO AQUÍ: Usamos el puerto 44357 que es el que tu proyecto usa realmente
                        return_url = $"https://localhost:{puertoCorrecto}/PayPal/Success",
                        cancel_url = $"https://localhost:{puertoCorrecto}/PayPal/Cancel",
                        user_action = "PAY_NOW",
                        shipping_preference = "NO_SHIPPING"
                    }
                };

                var jsonContent = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(orderRequest), Encoding.UTF8, "application/json");
                var response = await client.PostAsync($"{_baseUrl}/v2/checkout/orders", jsonContent);
                var content = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(content);

                if (json["links"] != null)
                {
                    foreach (var link in json["links"])
                    {
                        if (link["rel"].ToString() == "approve") return link["href"].ToString();
                    }
                }

                return null;
            }
        }
    }
}