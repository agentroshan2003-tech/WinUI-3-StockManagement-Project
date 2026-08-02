using Microsoft.UI.Xaml.Controls;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class WarehouseDialog : ContentDialog
    {
        private readonly Warehouse _warehouse;

        public Warehouse? Result { get; private set; }

        public WarehouseDialog(Warehouse? existing = null)
        {
            this.InitializeComponent();
            _warehouse = existing ?? new Warehouse();

            NameBox.Text = _warehouse.Name;
            AddressBox.Text = _warehouse.Address ?? "";
            CapacityNoteBox.Text = _warehouse.CapacityNote ?? "";
            ReorderThresholdBox.Value = _warehouse.ReorderThresholdPct;

            this.PrimaryButtonClick += OnPrimaryButtonClick;
        }

        private void OnPrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var name = NameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ErrorText.Text = "Warehouse name is required.";
                ErrorText.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
                args.Cancel = true;
                return;
            }

            _warehouse.Name = name;
            _warehouse.Address = string.IsNullOrWhiteSpace(AddressBox.Text) ? null : AddressBox.Text.Trim();
            _warehouse.CapacityNote = string.IsNullOrWhiteSpace(CapacityNoteBox.Text) ? null : CapacityNoteBox.Text.Trim();
            _warehouse.ReorderThresholdPct = double.IsNaN(ReorderThresholdBox.Value) ? 20 : (int)ReorderThresholdBox.Value;

            Result = _warehouse;
        }
    }
}