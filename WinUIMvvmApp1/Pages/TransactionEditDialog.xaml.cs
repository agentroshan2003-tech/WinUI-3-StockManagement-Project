using Microsoft.UI.Xaml.Controls;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class TransactionEditDialog : ContentDialog
    {
        private readonly StockTransaction _transaction;

        public StockTransaction? Result { get; private set; }

        public TransactionEditDialog(StockTransaction existing, List<ItemOption> items, List<Warehouse> warehouses, List<StaffMember> staff)
        {
            this.InitializeComponent();
            _transaction = existing;

            ItemCombo.ItemsSource = items;
            WarehouseCombo.ItemsSource = warehouses;
            StaffCombo.ItemsSource = staff;

            StockInRadio.IsChecked = existing.TransactionType == "IN";
            StockOutRadio.IsChecked = existing.TransactionType == "OUT";
            ItemCombo.SelectedItem = items.FirstOrDefault(i => i.Item.Id == existing.ItemId);
            WarehouseCombo.SelectedItem = warehouses.FirstOrDefault(w => w.Id == existing.WarehouseId);
            StaffCombo.SelectedItem = staff.FirstOrDefault(s => s.Id == existing.StaffId);
            QuantityBox.Value = (double)existing.Quantity;
            UnitCostBox.Value = existing.UnitCost.HasValue ? (double)existing.UnitCost.Value : double.NaN;
            ReferenceNoBox.Text = existing.ReferenceNo ?? "";
            LinkedToBox.Text = existing.LinkedTo ?? "";
            RemarksBox.Text = existing.Remarks ?? "";

            this.PrimaryButtonClick += OnPrimaryButtonClick;
        }

        private void OnPrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var selectedItem = (ItemCombo.SelectedItem as ItemOption)?.Item;
            var quantity = QuantityBox.Value;

            if (selectedItem is null)
            {
                ShowError("Please select an item.");
                args.Cancel = true;
                return;
            }

            if (double.IsNaN(quantity) || quantity <= 0)
            {
                ShowError("Quantity cannot be zero.");
                args.Cancel = true;
                return;
            }

            _transaction.ItemId = selectedItem.Id;
            _transaction.WarehouseId = (WarehouseCombo.SelectedItem as Warehouse)?.Id;
            _transaction.StaffId = (StaffCombo.SelectedItem as StaffMember)?.Id;
            _transaction.TransactionType = StockInRadio.IsChecked == true ? "IN" : "OUT";
            _transaction.Quantity = (decimal)quantity;
            _transaction.UnitCost = double.IsNaN(UnitCostBox.Value) ? null : (decimal)UnitCostBox.Value;
            _transaction.ReferenceNo = string.IsNullOrWhiteSpace(ReferenceNoBox.Text) ? null : ReferenceNoBox.Text.Trim();
            _transaction.LinkedTo = string.IsNullOrWhiteSpace(LinkedToBox.Text) ? null : LinkedToBox.Text.Trim();
            _transaction.Remarks = string.IsNullOrWhiteSpace(RemarksBox.Text) ? null : RemarksBox.Text.Trim();

            Result = _transaction;
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
        }
    }
}