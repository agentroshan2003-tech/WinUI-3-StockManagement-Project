using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Collections.ObjectModel;
using WinUIMvvmApp1.Models;
using Windows.UI;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class StockTransactionDialog : ContentDialog
    {
        private readonly string _transactionType;
        private readonly List<Item> _items;
        private bool _isBusy;

        public ObservableCollection<CartLine> Cart { get; } = new();
        public bool Saved { get; private set; }

        public StockTransactionDialog(string transactionType, List<Item> items, List<Warehouse> warehouses, List<StaffMember> staff)
        {
            this.InitializeComponent();

            _transactionType = transactionType;
            _items = items;

            var isStockIn = transactionType == "IN";
            Title = isStockIn ? "Stock In (Purchase) Entry" : "Stock Out (Sale) Entry";
            TypeBannerText.Text = isStockIn ? "Recording STOCK IN — Purchase / Received" : "Recording STOCK OUT — Sale / Issued";
            TypeBanner.Background = new SolidColorBrush(isStockIn
                ? Color.FromArgb(255, 46, 204, 113)
                : Color.FromArgb(255, 231, 76, 60));

            ItemCombo.ItemsSource = items.Select(i => new ItemOption { Item = i, Label = $"{i.ItemCode} - {i.Name}" }).ToList();
            WarehouseCombo.ItemsSource = warehouses;
            StaffCombo.ItemsSource = staff;

            CartList.ItemsSource = Cart;
            Cart.CollectionChanged += (_, _) => UpdateCartSummary();
            UpdateCartSummary();

            this.PrimaryButtonClick += OnSaveClick;
            this.SecondaryButtonClick += OnSaveAndPrintClick;
        }

        private void ItemCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_transactionType == "OUT" && ItemCombo.SelectedItem is ItemOption option)
            {
                var alreadyInCart = Cart.Where(c => c.Item.Id == option.Item.Id).Sum(c => c.Quantity);
                var remaining = option.Item.CurrentStock - alreadyInCart;
                AvailableStockText.Text = $"Available: {remaining:0.##} {option.Item.UnitOfMeasure} (after items already added)";
                AvailableStockText.Visibility = Visibility.Visible;
            }
            else
            {
                AvailableStockText.Visibility = Visibility.Collapsed;
            }
        }

        private void AddLine_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            var selectedItem = (ItemCombo.SelectedItem as ItemOption)?.Item;
            var quantity = QuantityBox.Value;

            if (selectedItem is null)
            {
                ShowError("Please select an item to add.");
                return;
            }

            if (double.IsNaN(quantity) || quantity <= 0)
            {
                ShowError("Enter a quantity greater than zero.");
                return;
            }

            var qty = (decimal)quantity;

            if (_transactionType == "OUT")
            {
                var alreadyInCart = Cart.Where(c => c.Item.Id == selectedItem.Id).Sum(c => c.Quantity);
                if (alreadyInCart + qty > selectedItem.CurrentStock)
                {
                    ShowError($"Stock Out exceeds available stock for {selectedItem.Name} ({selectedItem.CurrentStock:0.##} {selectedItem.UnitOfMeasure} available).");
                    return;
                }
            }

            var unitCost = double.IsNaN(UnitCostBox.Value) ? (decimal?)null : (decimal)UnitCostBox.Value;

            Cart.Add(new CartLine
            {
                Item = selectedItem,
                ItemLabel = $"{selectedItem.ItemCode} - {selectedItem.Name}",
                Quantity = qty,
                UnitOfMeasure = selectedItem.UnitOfMeasure,
                UnitCost = unitCost
            });

            ItemCombo.SelectedItem = null;
            QuantityBox.Value = double.NaN;
            UnitCostBox.Value = double.NaN;
            AvailableStockText.Visibility = Visibility.Collapsed;
        }

        private void RemoveLine_Click(object sender, RoutedEventArgs e)
        {
            var line = (CartLine)((Button)sender).Tag;
            Cart.Remove(line);
        }

        private void UpdateCartSummary()
        {
            EmptyCartText.Visibility = Cart.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            var grandTotal = Cart.Where(c => c.UnitCost.HasValue).Sum(c => c.UnitCost!.Value * c.Quantity);
            GrandTotalText.Text = grandTotal > 0 ? $"Grand Total: {grandTotal:C}" : "";
        }

        private List<StockTransaction> BuildTransactions()
        {
            var warehouseId = (WarehouseCombo.SelectedItem as Warehouse)?.Id;
            var staffId = (StaffCombo.SelectedItem as StaffMember)?.Id;
            var referenceNo = string.IsNullOrWhiteSpace(ReferenceNoBox.Text) ? null : ReferenceNoBox.Text.Trim();
            var linkedTo = string.IsNullOrWhiteSpace(LinkedToBox.Text) ? null : LinkedToBox.Text.Trim();
            var remarks = string.IsNullOrWhiteSpace(RemarksBox.Text) ? null : RemarksBox.Text.Trim();

            return Cart.Select(line => new StockTransaction
            {
                ItemId = line.Item.Id,
                WarehouseId = warehouseId,
                StaffId = staffId,
                TransactionType = _transactionType,
                Quantity = line.Quantity,
                UnitCost = line.UnitCost,
                ReferenceNo = referenceNo,
                LinkedTo = linkedTo,
                Remarks = remarks
            }).ToList();
        }

        private async void OnSaveClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var deferral = args.GetDeferral();
            args.Cancel = true;

            if (_isBusy) { deferral.Complete(); return; }

            if (Cart.Count == 0)
            {
                ShowError("Add at least one item before saving.");
                deferral.Complete();
                return;
            }

            _isBusy = true;
            try
            {
                foreach (var transaction in BuildTransactions())
                    await App.Data.AddStockTransactionAsync(transaction);

                Saved = true;
                this.Hide();
            }
            catch (Exception ex)
            {
                ShowError($"Failed to save transactions: {ex.Message}");
            }
            finally
            {
                _isBusy = false;
                deferral.Complete();
            }
        }

        private async void OnSaveAndPrintClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var deferral = args.GetDeferral();
            args.Cancel = true;

            if (_isBusy) { deferral.Complete(); return; }

            if (Cart.Count == 0)
            {
                ShowError("Add at least one item before saving.");
                deferral.Complete();
                return;
            }

            _isBusy = true;
            try
            {
                var saved = new List<StockTransaction>();
                foreach (var transaction in BuildTransactions())
                    saved.Add(await App.Data.AddStockTransactionAsync(transaction));

                var warehouse = WarehouseCombo.SelectedItem as Warehouse;
                var staff = StaffCombo.SelectedItem as StaffMember;

                var voucher = new StockVoucherControl();
                voucher.Load(_transactionType, saved, _items, warehouse, staff);

                Saved = true;
                this.Hide();

                await App.Printing.PrintAsync(voucher, "Stock Voucher");
            }
            catch (Exception ex)
            {
                ShowError($"Failed to save/print transactions: {ex.Message}");
            }
            finally
            {
                _isBusy = false;
                deferral.Complete();
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void HideError() => ErrorText.Visibility = Visibility.Collapsed;
    }

    public class CartLine
    {
        public Item Item { get; set; } = new();
        public string ItemLabel { get; set; } = "";
        public decimal Quantity { get; set; }
        public string UnitOfMeasure { get; set; } = "";
        public decimal? UnitCost { get; set; }

        public string QuantityDisplay => $"{Quantity:0.##} {UnitOfMeasure}";
        public string UnitCostDisplay => UnitCost.HasValue ? UnitCost.Value.ToString("C") : "-";
        public string TotalDisplay => UnitCost.HasValue ? (UnitCost.Value * Quantity).ToString("C") : "-";
    }
}