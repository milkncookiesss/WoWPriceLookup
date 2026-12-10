using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using WoWPriceLookup.WoWApi;

namespace WoWPriceLookup.Services
{
  public class SearchService
  {
    private readonly WoWApiClient _wowApiClient;
    private readonly PriceCalculationService _priceCalculationService;

    public SearchService(WoWApiClient wowApiClient)
    {
      _wowApiClient = wowApiClient;
      _priceCalculationService = new PriceCalculationService();
    }

    public async Task<string> SearchItemAsync(string itemName)
    {
      try
      {
        Console.WriteLine($"[WOW_API] Searching for item: '{itemName}'");

        var searchResult = await _wowApiClient.SearchItemAsync(itemName);

        Console.WriteLine($"[WOW_API] Search response for '{itemName}': {searchResult}");

        var results = searchResult["results"] as JArray;
        if (results == null || results.Count == 0)
        {
          return $"No items found matching '{itemName}'.";
        }

        var firstResult = results[0];
        var itemData = firstResult["data"] as JObject;
        var itemId = itemData?["id"]?.ToString();
        var itemNameActual = itemData?["name"]?.ToString() ?? itemName;

        if (string.IsNullOrEmpty(itemId))
        {
          return $"Found item '{itemNameActual}' but could not retrieve item ID.";
        }

        return await LookupPricesAsync(itemNameActual, int.Parse(itemId));
      }
      catch (Exception ex)
      {
        return $"Error searching for item '{itemName}': {ex.Message}";
      }
    }

    public async Task<string> SearchItemByIdAsync(int itemId)
    {
      try
      {
        Console.WriteLine($"[WOW_API] Looking up item ID: {itemId}");

        return await LookupPricesAsync($"Item {itemId}", itemId);
      }
      catch (Exception ex)
      {
        return $"Error looking up item ID {itemId}: {ex.Message}";
      }
    }

    private async Task<string> LookupPricesAsync(string itemName, int itemId)
    {
      var prices = await GetItemPricesFromAuctionsAsync(itemId);

      if (prices == null || prices.Count == 0)
      {
        return $"No auction data available for '{itemName}'.";
      }

      var average = _priceCalculationService.CalculateAverage(prices);
      var median = _priceCalculationService.CalculateMedian(prices);
      var min = _priceCalculationService.GetMinPrice(prices);
      var max = _priceCalculationService.GetMaxPrice(prices);

      return $"**{itemName}** (ID: {itemId})\n" +
             $"**Average:** {average:F2} gold\n" +
             $"**Median:** {median:F2} gold\n" +
             $"**Min:** {min:F2} gold\n" +
             $"**Max:** {max:F2} gold\n" +
             $"**Samples:** {prices.Count}";
    }

    private async Task<List<decimal>> GetItemPricesFromAuctionsAsync(int itemId)
    {
      var prices = new List<decimal>();

      try
      {
        var connectedRealms = await _wowApiClient.GetConnectedRealmsAsync();

        foreach (var realm in connectedRealms)
        {
          var realmObj = realm as JObject;
          if (realmObj == null) continue;

          var href = realmObj["href"]?.ToString();
          if (string.IsNullOrEmpty(href)) continue;

          var pathPart = href.Split('?')[0];
          var hrefParts = pathPart.Split('/');
          var connectedRealmIdStr = hrefParts.LastOrDefault();
          if (!int.TryParse(connectedRealmIdStr, out var connectedRealmId)) continue;

          Console.WriteLine($"[WOW_API] Fetching auction houses for connected realm {connectedRealmId}");
          var auctionHouses = await GetAuctionHouseIndexWithFallbackAsync(connectedRealmId);

          foreach (var auctionHouse in auctionHouses)
          {
            var auctionHouseId = auctionHouse["id"]?.ToObject<int>();
            if (!auctionHouseId.HasValue) continue;

            Console.WriteLine($"[WOW_API] Fetching auctions for realm {connectedRealmId}, auction house {auctionHouseId.Value}");
            var auctions = await GetAuctionsWithFallbackAsync(connectedRealmId, auctionHouseId.Value);

            var auctionsArray = auctions["auctions"] as JArray;
            Console.WriteLine($"[WOW_API] Auction response for realm {connectedRealmId}, AH {auctionHouseId.Value}: {auctionsArray?.Count ?? 0} auctions");
            if (auctionsArray == null) continue;

            foreach (var auction in auctionsArray)
            {
              var auctionItemId = auction["item"]?["id"]?.ToObject<int>();
              if (auctionItemId != itemId) continue;

              var buyout = auction["buyout"]?.ToObject<decimal>();
              if (buyout.HasValue && buyout.Value > 0)
              {
                prices.Add(buyout.Value / 10000m);
              }

              if (prices.Count >= 100) break;
            }

            if (prices.Count >= 100) break;
          }

          if (prices.Count >= 100) break;
        }
      }
      catch
      {
      }

      return prices;
    }

    private async Task<JArray> GetAuctionHouseIndexWithFallbackAsync(int connectedRealmId)
    {
      string[] namespaces = { "dynamic-classic", "dynamic-classic-us", "dynamic-classic1x-us", "dynamic-forever-us" };
      foreach (var ns in namespaces)
      {
        try
        {
          return await _wowApiClient.GetAuctionHouseIndexAsync(connectedRealmId, ns);
        }
        catch
        {
          continue;
        }
      }
      return new JArray();
    }

    private async Task<JObject> GetAuctionsWithFallbackAsync(int connectedRealmId, int auctionHouseId)
    {
      string[] namespaces = { "dynamic-classic", "dynamic-classic-us", "dynamic-classic1x-us", "dynamic-forever-us" };
      foreach (var ns in namespaces)
      {
        try
        {
          return await _wowApiClient.GetAuctionsAsync(connectedRealmId, auctionHouseId, ns);
        }
        catch
        {
          continue;
        }
      }
      return new JObject();
    }

    public async Task<string> GetItemInfoAsync(string itemID)
    {
      return await Task.FromResult($"Item ID: {itemID}");
    }
  }
}
