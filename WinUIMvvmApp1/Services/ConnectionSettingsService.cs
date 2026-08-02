using Windows.Storage;

namespace WinUIMvvmApp1.Services
{
    public class ConnectionSettingsService
    {
        private const string UrlKey = "Connection_SupabaseUrl";
        private const string AnonKeyKey = "Connection_SupabaseAnonKey";

        public string? GetUrlOverride()
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            var value = localSettings.Values.TryGetValue(UrlKey, out var v) ? v as string : null;
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        public string? GetAnonKeyOverride()
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            var value = localSettings.Values.TryGetValue(AnonKeyKey, out var v) ? v as string : null;
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        public void SaveOverride(string url, string anonKey)
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            localSettings.Values[UrlKey] = url.Trim();
            localSettings.Values[AnonKeyKey] = anonKey.Trim();
        }

        public bool HasOverride() => GetUrlOverride() is not null && GetAnonKeyOverride() is not null;
    }
}