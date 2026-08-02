using Supabase.Gotrue;
using Windows.Storage;

namespace WinUIMvvmApp1.Services
{
    public class AuthService
    {
        private const string AccessTokenKey = "Supabase_AccessToken";
        private const string RefreshTokenKey = "Supabase_RefreshToken";

        private readonly Supabase.Client _client;

        public AuthService(AppConfig config)
        {
            _client = new Supabase.Client(config.SupabaseUrl, config.SupabaseAnonKey, new Supabase.SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = false
            });
        }

        public Session? CurrentSession => _client.Auth.CurrentSession;

        public Supabase.Client Client => _client;

        public async Task InitializeAsync()
        {
            await _client.InitializeAsync();

            var savedAccessToken = ReadSetting(AccessTokenKey);
            var savedRefreshToken = ReadSetting(RefreshTokenKey);

            if (!string.IsNullOrEmpty(savedAccessToken) && !string.IsNullOrEmpty(savedRefreshToken))
            {
                try
                {
                    await _client.Auth.SetSession(savedAccessToken, savedRefreshToken);
                }
                catch
                {
                    ClearSavedSession();
                }
            }
        }

        public async Task<Session?> SignInAsync(string email, string password)
        {
            var session = await _client.Auth.SignInWithPassword(email, password);
            SaveSession(session);
            return session;
        }

        public async Task<Session?> SignUpAsync(string email, string password)
        {
            var session = await _client.Auth.SignUp(email, password);
            SaveSession(session);
            return session;
        }

        public async Task SignOutAsync()
        {
            await _client.Auth.SignOut();
            ClearSavedSession();
        }

        private static void SaveSession(Session? session)
        {
            if (session is null) return;

            var localSettings = ApplicationData.Current.LocalSettings;
            localSettings.Values[AccessTokenKey] = session.AccessToken;
            localSettings.Values[RefreshTokenKey] = session.RefreshToken;
        }

        private static void ClearSavedSession()
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            localSettings.Values.Remove(AccessTokenKey);
            localSettings.Values.Remove(RefreshTokenKey);
        }

        private static string? ReadSetting(string key)
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            return localSettings.Values.TryGetValue(key, out var value) ? value as string : null;
        }
    }
}