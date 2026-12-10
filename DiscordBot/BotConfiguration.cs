using System;
using System.IO;

namespace WoWPriceLookup.DiscordBot
{
  public class BotConfiguration
  {
    public string Token { get; set; }
    public string Prefix { get; set; } = "!";
    public string ApplicationId { get; set; }

    public BotConfiguration()
    {
      Token = Environment.GetEnvironmentVariable("DISCORD_TOKEN");
      ApplicationId = Environment.GetEnvironmentVariable("DISCORD_APPLICATION_ID");

      if (string.IsNullOrEmpty(Token) || string.IsNullOrEmpty(ApplicationId))
      {
        string tokenPath = Path.Combine(Directory.GetCurrentDirectory(), "token.txt");
        if (File.Exists(tokenPath))
        {
          var lines = File.ReadAllLines(tokenPath);
          foreach (var line in lines)
          {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("DISCORD_TOKEN ="))
              Token = trimmed.Substring("DISCORD_TOKEN =".Length).Trim();
            else if (trimmed.StartsWith("APPLICATION_ID ="))
              ApplicationId = trimmed.Substring("APPLICATION_ID =".Length).Trim();
          }
        }
      }
    }
  }
}
