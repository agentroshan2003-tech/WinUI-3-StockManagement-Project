using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class WarehousesPage : Page
    {
        public ObservableCollection<WarehouseRow> Rows { get; } = new();

        public WarehousesPage()
        {
            this.InitializeComponent();
            WarehousesList.ItemsSource = Rows;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            LoadingRing.IsActive = true;
            EmptyState.Visibility = Visibility.Collapsed;

            try
            {
                var warehouses = await App.Data.GetWarehousesAsync();

                Rows.Clear();
                foreach (var warehouse in warehouses)
                    Rows.Add(new WarehouseRow { Warehouse = warehouse });

                EmptyState.Visibility = Rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }

        private async void AddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new WarehouseDialog { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.AddWarehouseAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void EditWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var row = (WarehouseRow)((Button)sender).Tag;
            var dialog = new WarehouseDialog(row.Warehouse) { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.UpdateWarehouseAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void DeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var row = (WarehouseRow)((Button)sender).Tag;

            var confirm = new ContentDialog
            {
                Title = "Delete Warehouse",
                Content = $"Delete \"{row.Name}\"? This cannot be undone.",
                PrimaryButtonText = "Delete",
                SecondaryButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Secondary,
                XamlRoot = this.XamlRoot
            };

            if (await confirm.ShowAsync() == ContentDialogResult.Primary)
            {
                await App.Data.DeleteWarehouseAsync(row.Warehouse.Id);
                await LoadAsync();
            }
        }
    }

    public class WarehouseRow
    {
        public Warehouse Warehouse { get; set; } = new();
        public string Name => Warehouse.Name;
        public string Address => Warehouse.Address ?? "-";
        public string ReorderThresholdDisplay => $"{Warehouse.ReorderThresholdPct}%";
    }
}