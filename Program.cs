namespace WoWPriceLookup
{
  class Program
  {
    static void Main(string[] args)
    {
      var bot = new WoWPriceLookup.DiscordBot.DiscordBot();
      bot.StartAsync().Wait();
    }
  }
}
