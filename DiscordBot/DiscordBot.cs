using System;
using System.Threading.Tasks;
using Discord;
using Discord.Commands;
using Discord.WebSocket;
using WoWPriceLookup.WoWApi;
using WoWPriceLookup.Services;

namespace WoWPriceLookup.DiscordBot
{
    public class DiscordBot
    {
        private readonly DiscordSocketClient _client;
        private readonly BotConfiguration _config;
        private readonly SearchService _searchService;
        private readonly PriceCalculationService _priceCalculationService;

        public DiscordBot()
        {
            _client = new DiscordSocketClient();
            _config = new BotConfiguration();
            _searchService = new SearchService();
            _priceCalculationService = new PriceCalculationService();
        }

        public async Task StartAsync()
        {
            if (string.IsNullOrEmpty(_config.Token))
            {
                throw new InvalidOperationException("Discord bot token not found. Please set the DISCORD_TOKEN environment variable.");
            }

            _client.Log += Log;
            _client.Ready += ClientReady;

            await _client.LoginAsync(TokenType.Bot, _config.Token);
            await _client.StartAsync();

            // Block this task until the bot stops running.
            await Task.Delay(-1);
        }

        private Task ClientReady()
        {
            Console.WriteLine($"Logged in as {_client.CurrentUser}!");
            return Task.CompletedTask;
        }

        private Task Log(LogMessage msg)
        {
            Console.WriteLine(msg.ToString());
            return Task.CompletedTask;
        }
    }
}