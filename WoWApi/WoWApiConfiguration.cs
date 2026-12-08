using System;

namespace WoWPriceLookup.WoWApi
{
    public class WoWApiConfiguration
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string Region { get; set; } = "us";
        public string Locale { get; set; } = "en_US";

        public WoWApiConfiguration()
        {
            // Try to get credentials from environment variables
            ClientId = Environment.GetEnvironmentVariable("BLIZZARD_CLIENT_ID");
            ClientSecret = Environment.GetEnvironmentVariable("BLIZZARD_CLIENT_SECRET");
            
            // If not found, set to empty values (will be handled later)
            if (string.IsNullOrEmpty(ClientId) || string.IsNullOrEmpty(ClientSecret))
            {
                ClientId = "";
                ClientSecret = "";
            }
        }
    }
}