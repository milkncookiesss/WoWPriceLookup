using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Discord;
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
    private readonly WoWApiClient _wowApiClient;

    public DiscordBot()
    {
      _client = new DiscordSocketClient();
      _config = new BotConfiguration();
      var wowConfig = new WoWApiConfiguration();
      _wowApiClient = new WoWApiClient(wowConfig);
      _searchService = new SearchService(_wowApiClient);
      _priceCalculationService = new PriceCalculationService();
    }

    public async Task StartAsync()
    {
      if (string.IsNullOrEmpty(_config.Token))
      {
        throw new InvalidOperationException("Discord bot token not found. Please set the DISCORD_TOKEN environment variable.");
      }

      if (string.IsNullOrEmpty(_config.ApplicationId))
      {
        throw new InvalidOperationException("Discord application ID not found. Please set the DISCORD_APPLICATION_ID environment variable or update token.txt.");
      }

      _client.Log += Log;
      _client.Ready += ClientReady;
      _client.InteractionCreated += HandleInteraction;

      await _client.LoginAsync(TokenType.Bot, _config.Token);
      await _client.StartAsync();

      await Task.Delay(-1);
    }

    private async Task ClientReady()
    {
      Console.WriteLine($"Logged in as {_client.CurrentUser}!");

      await RegisterSlashCommandAsync();
      Console.WriteLine("Slash command /price registered.");
    }

    private async Task RegisterSlashCommandAsync()
    {
      var url = $"https://discord.com/api/v10/applications/{_config.ApplicationId}/commands";

      using var httpClient = new HttpClient();
      httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bot", _config.Token);

      var command = new
      {
        name = "price",
        description = "Look up a WoW item's auction house price",
        options = new[]
        {
          new
          {
            name = "item",
            type = 3,
            description = "Item name to search for",
            required = false
          },
          new
          {
            name = "item_id",
            type = 4,
            description = "Item ID to look up directly",
            required = false
          }
        }
      };

      var json = JsonSerializer.Serialize(command);
      var content = new StringContent(json, Encoding.UTF8, "application/json");

      var response = await httpClient.PostAsync(url, content);
      response.EnsureSuccessStatusCode();

      var responseContent = await response.Content.ReadAsStringAsync();
      Console.WriteLine($"Command registration response: {responseContent}");
    }

    private async Task HandleInteraction(SocketInteraction interaction)
    {
      if (interaction is not SocketSlashCommand slashCommand) return;

      if (slashCommand.CommandName == "price")
      {
        await slashCommand.DeferAsync();

        var itemOption = slashCommand.Data.Options.FirstOrDefault(o => o.Name == "item");
        var itemIdOption = slashCommand.Data.Options.FirstOrDefault(o => o.Name == "item_id");

        if (itemIdOption?.Value is int itemId)
        {
          Console.WriteLine($"[DISCORD] User requested price lookup for item ID: {itemId}");

          try
          {
            var result = await _searchService.SearchItemByIdAsync(itemId);
            Console.WriteLine($"[DISCORD] Price lookup result for item ID {itemId}: {result}");
            await slashCommand.FollowupAsync(result);
          }
          catch (Exception ex)
          {
            await slashCommand.FollowupAsync($"Error looking up item ID {itemId}: {ex.Message}");
          }
          return;
        }

        if (itemOption?.Value is not string itemName)
        {
          await slashCommand.FollowupAsync("Please provide an item name or item ID.");
          return;
        }

        Console.WriteLine($"[DISCORD] User requested price lookup for item: '{itemName}'");

        try
        {
          var result = await _searchService.SearchItemAsync(itemName);
          Console.WriteLine($"[DISCORD] Price lookup result for '{itemName}': {result}");
          await slashCommand.FollowupAsync(result);
        }
        catch (Exception ex)
        {
          await slashCommand.FollowupAsync($"Error looking up item: {ex.Message}");
        }
      }
    }

    private Task Log(LogMessage msg)
    {
      Console.WriteLine(msg.ToString());
      return Task.CompletedTask;
    }
  }
}
