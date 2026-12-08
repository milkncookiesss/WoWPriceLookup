using WoWPriceLookup.DiscordBot;

namespace WoWPriceLookup
{
    class Program
    {
        static void Main(string[] args)
        {
            var bot = new DiscordBot();
            bot.StartAsync().Wait();
        }
    }
}