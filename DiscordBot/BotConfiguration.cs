using System;
using System.IO;

namespace WoWPriceLookup.DiscordBot
{
    public class BotConfiguration
    {
        public string Token { get; set; }
        public string Prefix { get; set; } = "!";

        public BotConfiguration()
        {
            // Try to get token from environment variable first
            Token = Environment.GetEnvironmentVariable("DISCORD_TOKEN");
            
            // If not found, try to read from a local file
            if (string.IsNullOrEmpty(Token))
            {
                string tokenPath = Path.Combine(Directory.GetCurrentDirectory(), "token.txt");
                if (File.Exists(tokenPath))
                {
                    Token = File.ReadAllText(tokenPath).Trim();
                }
            }
        }
    }
}