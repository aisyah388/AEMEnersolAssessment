using System.Net.Http.Headers;

namespace AEMEnersolAssessment.Features.PlatformWell
{
    public class ApiLogin
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public ApiLogin(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task<string> LoginAsync()
        {
            var body = new
            {
                username = _config["Aem:Username"],
                password = _config["Aem:Password"]
            };

            var res = await _http.PostAsJsonAsync("Account/Login", body);
            res.EnsureSuccessStatusCode();

            // the API returns the token as a plain JSON string
            return (await res.Content.ReadFromJsonAsync<string>())!;
        }

        public async Task<List<PlatformDto>> GetPlatformWellAsync(string token, bool dummy)
        {
            var url = dummy ? "PlatformWell/GetPlatformWellDummy" : "PlatformWell/GetPlatformWellActual";

            var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var res = await _http.SendAsync(req);
            res.EnsureSuccessStatusCode();

            return await res.Content.ReadFromJsonAsync<List<PlatformDto>>() ?? new();
        }
    }
}
