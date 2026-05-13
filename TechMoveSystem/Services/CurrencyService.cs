using System.Net.Http;
using Newtonsoft.Json.Linq;

namespace TechMoveSystem.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;

        public CurrencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetUsdToZarRate()
        {
            var url = "https://open.er-api.com/v6/latest/USD";

            var response = await _httpClient.GetStringAsync(url);

            var json = JObject.Parse(response);

            return (decimal)json["rates"]["ZAR"];
        }
    }
}