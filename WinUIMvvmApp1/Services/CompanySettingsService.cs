using Windows.Storage;

namespace WinUIMvvmApp1.Services
{
    public class CompanySettingsService
    {
        private const string CompanyNameKey = "Company_Name";
        private const string CompanyCityKey = "Company_City";
        private const string AdminNameKey = "Company_AdminName";
        private const string AdminEmailKey = "Company_AdminEmail";
        private const string DefaultCompanyName = "Construction Stock Management";

        public string GetCompanyName()
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            var value = localSettings.Values.TryGetValue(CompanyNameKey, out var v) ? v as string : null;
            return string.IsNullOrWhiteSpace(value) ? DefaultCompanyName : value;
        }

        public void SetCompanyName(string name)
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            localSettings.Values[CompanyNameKey] = string.IsNullOrWhiteSpace(name) ? DefaultCompanyName : name.Trim();
        }

        public string GetCompanyCity()
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            var value = localSettings.Values.TryGetValue(CompanyCityKey, out var v) ? v as string : null;
            return value ?? "";
        }

        public void SetCompanyCity(string city)
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            localSettings.Values[CompanyCityKey] = city?.Trim() ?? "";
        }

        public string GetAdminName()
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            var value = localSettings.Values.TryGetValue(AdminNameKey, out var v) ? v as string : null;
            return value ?? "";
        }

        public void SetAdminName(string name)
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            localSettings.Values[AdminNameKey] = name?.Trim() ?? "";
        }

        public string GetAdminEmail()
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            var value = localSettings.Values.TryGetValue(AdminEmailKey, out var v) ? v as string : null;
            return value ?? "";
        }

        public void SetAdminEmail(string email)
        {
            var localSettings = ApplicationData.Current.LocalSettings;
            localSettings.Values[AdminEmailKey] = email?.Trim() ?? "";
        }
    }
}