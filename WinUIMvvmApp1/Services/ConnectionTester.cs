using System.Net.Http;

namespace WinUIMvvmApp1.Services
{
    public static class ConnectionTester
    {
        /// <summary>
        /// Verifies a Supabase URL + anon key pair are reachable and valid, without
        /// touching the app's active authenticated session. Hits PostgREST's root
        /// endpoint, which only requires a valid apikey header to respond.
        /// </summary>
        public static async Task<(bool Success, string Message)> TestAsync(string url, string anonKey)
        {
            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(anonKey))
                return (false, "Database URL and Anon Key are both required.");

            if (!Uri.TryCreate(url.TrimEnd('/'), UriKind.Absolute, out var baseUri))
                return (false, "Database URL is not a valid URL.");

            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                http.DefaultRequestHeaders.Add("apikey", anonKey);

                var response = await http.GetAsync(new Uri(baseUri, "/rest/v1/"));

                if (response.IsSuccessStatusCode)
                    return (true, "Connection successful.");

                if ((int)response.StatusCode == 401 || (int)response.StatusCode == 403)
                    return (false, "Connected to the server, but the Anon Key was rejected.");

                return (false, $"Server responded with status {(int)response.StatusCode}.");
            }
            catch (TaskCanceledException)
            {
                return (false, "Connection timed out. Check the URL and your network.");
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Could not reach the server: {ex.Message}");
            }
        }
    }
}