using System.IO;
using System.Text.Json;

namespace WinUIMvvmApp1.Services
{
    public class AppConfig
    {
        public string SupabaseUrl { get; init; } = "";
        public string SupabaseAnonKey { get; init; } = "";

        public static AppConfig Load()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var stream = File.OpenRead(path);
            var root = JsonSerializer.Deserialize<JsonElement>(stream);
            var supabase = root.GetProperty("Supabase");

            var config = new AppConfig
            {
                SupabaseUrl = supabase.GetProperty("Url").GetString() ?? "",
                SupabaseAnonKey = supabase.GetProperty("AnonKey").GetString() ?? ""
            };

            var connectionSettings = new ConnectionSettingsService();
            var urlOverride = connectionSettings.GetUrlOverride();
            var anonKeyOverride = connectionSettings.GetAnonKeyOverride();

            if (urlOverride is not null && anonKeyOverride is not null)
            {
                config = new AppConfig
                {
                    SupabaseUrl = urlOverride,
                    SupabaseAnonKey = anonKeyOverride
                };
            }

            return config;
        }
    }
}