using System;
using System.IO;

namespace WoWPriceLookup.WoWApi
{
  public class WoWApiConfiguration
  {
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string Region { get; set; } = "us";
    public string Locale { get; set; } = "en_US";
    public string Namespace { get; set; } = "dynamic-classic";

    public WoWApiConfiguration()
    {
      ClientId = Environment.GetEnvironmentVariable("BLIZZARD_CLIENT_ID");
      ClientSecret = Environment.GetEnvironmentVariable("BLIZZARD_CLIENT_SECRET");

      if (string.IsNullOrEmpty(ClientId) || string.IsNullOrEmpty(ClientSecret))
      {
        string tokenPath = Path.Combine(Directory.GetCurrentDirectory(), "token.txt");
        if (File.Exists(tokenPath))
        {
          var lines = File.ReadAllLines(tokenPath);
          foreach (var line in lines)
          {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("CLIENT_ID ="))
              ClientId = trimmed.Substring("CLIENT_ID =".Length).Trim();
            else if (trimmed.StartsWith("CLIENT_SECRET ="))
              ClientSecret = trimmed.Substring("CLIENT_SECRET =".Length).Trim();
          }
        }
      }

      if (string.IsNullOrEmpty(ClientId))
        ClientId = "";
      if (string.IsNullOrEmpty(ClientSecret))
        ClientSecret = "";
    }
  }
}
