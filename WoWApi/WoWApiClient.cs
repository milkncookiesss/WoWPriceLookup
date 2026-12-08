using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace WoWPriceLookup.WoWApi
{
    public class WoWApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly WoWApiConfiguration _config;
        private string _accessToken;

        public WoWApiClient(WoWApiConfiguration config)
        {
            _config = config;
            _httpClient = new HttpClient();
        }

        public async Task<string> GetAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken))
                return _accessToken;

            var request = new HttpRequestMessage(HttpMethod.Post, "https://us.battle.net/oauth/token");
            
            var credentials = Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes($"{_config.ClientId}:{_config.ClientSecret}"));
            
            request.Headers.Add("Authorization", $"Basic {credentials}");
            request.Content = new StringContent("grant_type=client_credentials");

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            
            var tokenResponse = JsonConvert.DeserializeObject<AccessTokenResponse>(content);
            _accessToken = tokenResponse.AccessToken;
            
            return _accessToken;
        }

        public async Task<string> GetAuctionDataAsync(string itemID)
        {
            // This will be implemented in Phase 2
            throw new NotImplementedException("This method will be implemented in Phase 2");
        }

        private class AccessTokenResponse
        {
            public string AccessToken { get; set; }
            public int ExpiresIn { get; set; }
        }
    }
}