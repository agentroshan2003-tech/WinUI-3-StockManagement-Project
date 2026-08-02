using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class SuppliersPage : Page
    {
        public ObservableCollection<SupplierRow> Rows { get; } = new();

        public SuppliersPage()
        {
            this.InitializeComponent();
            SuppliersList.ItemsSource = Rows;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            LoadingRing.IsActive = true;
            EmptyState.Visibility = Visibility.Collapsed;

            try
            {
                var suppliers = await App.Data.GetSuppliersAsync();

                Rows.Clear();
                foreach (var supplier in suppliers)
                    Rows.Add(new SupplierRow { Supplier = supplier });

                EmptyState.Visibility = Rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }

        private async void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SupplierDialog { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.AddSupplierAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            var row = (SupplierRow)((Button)sender).Tag;
            var dialog = new SupplierDialog(row.Supplier) { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.UpdateSupplierAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void DeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            var row = (SupplierRow)((Button)sender).Tag;

            var confirm = new ContentDialog
            {
                Title = "Delete Supplier",
                Content = $"Delete \"{row.Name}\"? This cannot be undone.",
                PrimaryButtonText = "Delete",
                SecondaryButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Secondary,
                XamlRoot = this.XamlRoot
            };

            if (await confirm.ShowAsync() == ContentDialogResult.Primary)
            {
                await App.Data.DeleteSupplierAsync(row.Supplier.Id);
                await LoadAsync();
            }
        }
    }

    public class SupplierRow
    {
        public Supplier Supplier { get; set; } = new();
        public string Name => Supplier.Name;
        public string ContactNumber => Supplier.ContactNumber ?? "-";
        public string Email => Supplier.Email ?? "-";
        public string Status => Supplier.Status;
    }
}