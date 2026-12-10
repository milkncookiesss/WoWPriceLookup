using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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
      _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
    }

    private string BaseUrl => $"https://{_config.Region}.api.blizzard.com";

    private async Task EnsureTokenAsync()
    {
      if (string.IsNullOrEmpty(_accessToken))
      {
        _accessToken = await GetAccessTokenAsync();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
      }
    }

    public async Task<string> GetAccessTokenAsync()
    {
      if (!string.IsNullOrEmpty(_accessToken))
        return _accessToken;

      var request = new HttpRequestMessage(HttpMethod.Post, "https://us.battle.net/oauth/token");

      var credentials = Convert.ToBase64String(
        System.Text.Encoding.UTF8.GetBytes($"{_config.ClientId}:{_config.ClientSecret}"));

      request.Headers.Add("Authorization", $"Basic {credentials}");
      request.Content = new StringContent("grant_type=client_credentials", System.Text.Encoding.UTF8, "application/x-www-form-urlencoded");

      var response = await _httpClient.SendAsync(request);
      var content = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
      {
        throw new Exception($"Blizzard OAuth failed ({(int)response.StatusCode}): {content}");
      }

      var tokenResponse = JsonConvert.DeserializeObject<AccessTokenResponse>(content);
      if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.AccessToken))
      {
        throw new Exception($"Blizzard OAuth returned invalid response: {content}");
      }
      _accessToken = tokenResponse.AccessToken;

      return _accessToken;
    }

    private async Task<string> GetAsync(string path, string namespaceValue)
    {
      await EnsureTokenAsync();

      var url = $"{BaseUrl}{path}?namespace={namespaceValue}&locale={_config.Locale}";
      var request = new HttpRequestMessage(HttpMethod.Get, url);
      request.Headers.Add("Battlenet-Namespace", namespaceValue);

      var response = await _httpClient.SendAsync(request);
      var content = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
      {
        throw new Exception($"Blizzard API failed ({(int)response.StatusCode}) for {path}: {content}");
      }

      return content;
    }

    public async Task<JArray> GetConnectedRealmsAsync()
    {
      return await GetConnectedRealmsAsyncWithFallback();
    }

    public async Task<JArray> GetConnectedRealmsAsync(string namespaceValue)
    {
      var content = await GetAsync("/data/wow/connected-realm/index", namespaceValue);
      var result = JObject.Parse(content);
      return result["connected_realms"] as JArray ?? new JArray();
    }

    private async Task<JArray> GetConnectedRealmsAsyncWithFallback()
    {
      string[] namespaces = { _config.Namespace, $"dynamic-classic-{_config.Region}", $"dynamic-classic1x-{_config.Region}", $"dynamic-{_config.Region}", "dynamic-forever-us" };
      foreach (var ns in namespaces)
      {
        try
        {
          return await GetConnectedRealmsAsync(ns);
        }
        catch
        {
          continue;
        }
      }
      throw new Exception("Failed to get connected realms across all namespaces.");
    }

    public async Task<JObject> GetConnectedRealmAsync(int connectedRealmId)
    {
      var content = await GetAsync($"/data/wow/connected-realm/{connectedRealmId}", _config.Namespace);
      return JObject.Parse(content);
    }

    public async Task<JArray> GetAuctionHouseIndexAsync(int connectedRealmId)
    {
      return await GetAuctionHouseIndexAsync(connectedRealmId, _config.Namespace);
    }

    public async Task<JArray> GetAuctionHouseIndexAsync(int connectedRealmId, string namespaceValue)
    {
      var content = await GetAsync($"/data/wow/connected-realm/{connectedRealmId}/auctions/index", namespaceValue);
      var result = JObject.Parse(content);
      return result["auction_houses"] as JArray ?? new JArray();
    }

    public async Task<JObject> GetAuctionsAsync(int connectedRealmId, int auctionHouseId)
    {
      return await GetAuctionsAsync(connectedRealmId, auctionHouseId, _config.Namespace);
    }

    public async Task<JObject> GetAuctionsAsync(int connectedRealmId, int auctionHouseId, string namespaceValue)
    {
      var content = await GetAsync($"/data/wow/connected-realm/{connectedRealmId}/auctions/{auctionHouseId}", namespaceValue);
      return JObject.Parse(content);
    }

    public async Task<string> GetAuctionsRetailAsync(int connectedRealmId, string namespaceValue)
    {
      return await GetAsync($"/data/wow/connected-realm/{connectedRealmId}/auctions", namespaceValue);
    }

    public async Task<JObject> SearchItemAsync(string itemName)
    {
      return await SearchItemAsyncWithFallback(itemName);
    }

    public async Task<JObject> SearchItemAsync(string itemName, string namespaceValue)
    {
      var content = await GetAsync($"/data/wow/search/item?name.en_US={Uri.EscapeDataString(itemName)}", namespaceValue);
      return JObject.Parse(content);
    }

    private async Task<JObject> SearchItemAsyncWithFallback(string itemName)
    {
      string[] namespaces = { _config.Namespace, "dynamic-classic-us", "dynamic-classic1x-us", "dynamic-us", "dynamic-forever-us" };
      foreach (var ns in namespaces)
      {
        try
        {
          return await SearchItemAsync(itemName, ns);
        }
        catch
        {
          continue;
        }
      }
      throw new Exception($"Item search failed for '{itemName}' across all namespaces.");
    }

    private class AccessTokenResponse
    {
      [JsonProperty("access_token")]
      public string AccessToken { get; set; }

      [JsonProperty("expires_in")]
      public int ExpiresIn { get; set; }
    }
  }
}
