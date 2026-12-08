# WoW Price Lookup Discord Bot

A Discord bot that allows World of Warcraft players to look up item prices from the game's auction house.

## Features

- Search for World of Warcraft items by name
- Display price statistics (average, min, max, median)
- Integration with Blizzard's World of Warcraft API
- Discord bot interface with command handling

## Project Structure

```
WoWPriceLookup/
├── WoWPriceLookup.csproj
├── Program.cs
├── token.txt
├── DiscordBot/
│   ├── DiscordBot.cs
│   └── BotConfiguration.cs
├── WoWApi/
│   ├── WoWApiClient.cs
│   └── WoWApiConfiguration.cs
└── Services/
    ├── SearchService.cs
    └── PriceCalculationService.cs
```

## Setup Instructions

### Prerequisites
1. .NET 6.0 SDK installed
2. Discord bot token from [Discord Developer Portal](https://discord.com/developers/applications)
3. Blizzard Battle.net API credentials

### Installation Steps

1. **Set up the project:**
   ```bash
   dotnet restore
   ```

2. **Configure your bot:**
   - Set the `DISCORD_TOKEN` environment variable or update `token.txt`
   - Add your Blizzard Battle.net Client ID and Client Secret to `WoWApiConfiguration.cs`

3. **Build the project:**
   ```bash
   dotnet build
   ```

### Running the Bot

```bash
dotnet run
```

## Usage

Once running, use these commands in Discord:
- `!price [item name]` - Search for an item and display price information

## Project Status

This is a **Phase 1** implementation with basic structure. The actual API integration and full functionality will be implemented in Phase 2.

## Future Enhancements (Phase 2)

- Full Blizzard API integration for auction data
- Advanced price analysis and statistics
- Caching mechanisms for better performance
- Enhanced user interface with embeds
- Database storage for item history

## License

[MIT License](LICENSE)