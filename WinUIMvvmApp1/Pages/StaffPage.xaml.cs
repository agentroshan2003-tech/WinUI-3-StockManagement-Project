using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class StaffPage : Page
    {
        public ObservableCollection<StaffRow> Rows { get; } = new();

        public StaffPage()
        {
            this.InitializeComponent();
            StaffList.ItemsSource = Rows;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            LoadingRing.IsActive = true;
            EmptyState.Visibility = Visibility.Collapsed;

            try
            {
                var staff = await App.Data.GetStaffMembersAsync();

                Rows.Clear();
                foreach (var member in staff)
                    Rows.Add(new StaffRow { Staff = member });

                EmptyState.Visibility = Rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }

        private async void AddStaff_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new StaffDialog { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.AddStaffMemberAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void EditStaff_Click(object sender, RoutedEventArgs e)
        {
            var row = (StaffRow)((Button)sender).Tag;
            var dialog = new StaffDialog(row.Staff) { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.UpdateStaffMemberAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void DeleteStaff_Click(object sender, RoutedEventArgs e)
        {
            var row = (StaffRow)((Button)sender).Tag;

            var confirm = new ContentDialog
            {
                Title = "Delete User",
                Content = $"Delete \"{row.FullName}\"? This cannot be undone.",
                PrimaryButtonText = "Delete",
                SecondaryButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Secondary,
                XamlRoot = this.XamlRoot
            };

            if (await confirm.ShowAsync() == ContentDialogResult.Primary)
            {
                await App.Data.DeleteStaffMemberAsync(row.Staff.Id);
                await LoadAsync();
            }
        }
    }

    public class StaffRow
    {
        public StaffMember Staff { get; set; } = new();
        public string StaffCode => Staff.StaffCode;
        public string FullName => Staff.FullName;
        public string AssignedShift => Staff.AssignedShift ?? "-";
        public string Role => Staff.Role ?? "-";
        public string Status => Staff.Status;
    }
}