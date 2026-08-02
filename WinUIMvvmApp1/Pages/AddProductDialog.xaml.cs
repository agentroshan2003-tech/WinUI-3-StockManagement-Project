using Microsoft.UI.Xaml.Controls;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class AddProductDialog : ContentDialog
    {
        public Item? Result { get; private set; }

        public AddProductDialog(List<ItemCategory> categories)
        {
            this.InitializeComponent();
            CategoryCombo.ItemsSource = categories;
            this.PrimaryButtonClick += OnPrimaryButtonClick;
        }

        private void OnPrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var itemCode = ItemCodeBox.Text.Trim();
            var name = NameBox.Text.Trim();
            var unit = UnitBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(itemCode) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(unit))
            {
                ShowError("SKU, Product Name, and Unit of Measure are required.");
                args.Cancel = true;
                return;
            }

            Result = new Item
            {
                ItemCode = itemCode,
                Name = name,
                UnitOfMeasure = unit,
                CategoryId = (CategoryCombo.SelectedItem as ItemCategory)?.Id,
                CurrentStock = (decimal)(double.IsNaN(StockBox.Value) ? 0 : StockBox.Value),
                ReorderLevel = double.IsNaN(ReorderLevelBox.Value) ? null : (decimal)ReorderLevelBox.Value,
                UnitCost = double.IsNaN(UnitCostBox.Value) ? null : (decimal)UnitCostBox.Value
            };
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
        }
    }
}