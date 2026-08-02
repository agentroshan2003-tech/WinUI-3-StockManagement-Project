using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinUIMvvmApp1.Models;
using Windows.UI;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class StockEntryPage : Page
    {
        private List<Item> _items = new();

        public StockEntryPage()
        {
            this.InitializeComponent();
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            _items = await App.Data.GetItemsAsync();
            await LoadRecentTransactionsAsync();
        }

        private async Task LoadRecentTransactionsAsync()
        {
            var transactions = await App.Data.GetRecentStockTransactionsAsync();
            var itemsById = _items.ToDictionary(i => i.Id, i => i);

            var rows = transactions.Select(t => new TransactionRow
            {
                Transaction = t,
                DateDisplay = t.Timestamp.ToLocalTime().ToString("dd:MM:yy"),
                ItemName = itemsById.TryGetValue(t.ItemId, out var item) ? item.Name : "(unknown item)",
                TransactionType = t.TransactionType,
                QuantityDisplay = t.Quantity.ToString("0.##"),
                ReferenceNo = t.ReferenceNo ?? "-",
                TypeColor = new SolidColorBrush(t.TransactionType == "IN"
                    ? Color.FromArgb(255, 46, 204, 113)
                    : Color.FromArgb(255, 45, 108, 223))
            }).ToList();

            RecentTransactionsList.ItemsSource = rows;
        }

        private async void StockIn_Click(object sender, RoutedEventArgs e) => await OpenTransactionDialogAsync("IN");

        private async void StockOut_Click(object sender, RoutedEventArgs e) => await OpenTransactionDialogAsync("OUT");

        private async Task OpenTransactionDialogAsync(string transactionType)
        {
            var warehouses = await App.Data.GetWarehousesAsync();
            var staff = await App.Data.GetStaffMembersAsync();

            var dialog = new StockTransactionDialog(transactionType, _items, warehouses, staff) { XamlRoot = this.XamlRoot };
            await dialog.ShowAsync();

            if (dialog.Saved)
                await LoadAsync();
        }

        private async void EditTransaction_Click(object sender, RoutedEventArgs e)
        {
            var row = (TransactionRow)((Button)sender).Tag;
            var warehouses = await App.Data.GetWarehousesAsync();
            var staff = await App.Data.GetStaffMembersAsync();
            var itemOptions = _items.Select(i => new ItemOption { Item = i, Label = $"{i.ItemCode} - {i.Name}" }).ToList();

            var dialog = new TransactionEditDialog(row.Transaction, itemOptions, warehouses, staff) { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.UpdateStockTransactionAsync(dialog.Result);
                await LoadAsync();
            }
        }

        private async void DeleteTransaction_Click(object sender, RoutedEventArgs e)
        {
            var row = (TransactionRow)((Button)sender).Tag;

            var confirm = new ContentDialog
            {
                Title = "Delete Transaction",
                Content = $"Delete this {row.TransactionType} transaction for \"{row.ItemName}\"? Stock levels will be adjusted back. This cannot be undone.",
                PrimaryButtonText = "Delete",
                SecondaryButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Secondary,
                XamlRoot = this.XamlRoot
            };

            if (await confirm.ShowAsync() == ContentDialogResult.Primary)
            {
                await App.Data.DeleteStockTransactionAsync(row.Transaction.Id);
                await LoadAsync();
            }
        }
    }

    public class ItemOption
    {
        public Item Item { get; set; } = new();
        public string Label { get; set; } = "";
    }

    public class TransactionRow
    {
        public StockTransaction Transaction { get; set; } = new();
        public string DateDisplay { get; set; } = "";
        public string ItemName { get; set; } = "";
        public string TransactionType { get; set; } = "";
        public string QuantityDisplay { get; set; } = "";
        public string ReferenceNo { get; set; } = "";
        public SolidColorBrush TypeColor { get; set; } = new(Color.FromArgb(255, 154, 165, 199));
    }
}