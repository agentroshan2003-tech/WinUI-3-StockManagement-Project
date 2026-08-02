using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System.Collections.ObjectModel;
using WinUIMvvmApp1.Models;
using Windows.UI;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class ProductsPage : Page
    {
        private List<ItemCategory> _categories = new();
        private Dictionary<Guid, string> _categoryNamesById = new();

        public ObservableCollection<ProductRow> Rows { get; } = new();

        public ProductsPage()
        {
            this.InitializeComponent();
            ProductsList.ItemsSource = Rows;
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            LoadingRing.IsActive = true;
            EmptyState.Visibility = Visibility.Collapsed;

            try
            {
                _categories = await App.Data.GetCategoriesAsync();
                _categoryNamesById = _categories.ToDictionary(c => c.Id, c => c.Name);

                var items = await App.Data.GetItemsAsync();

                Rows.Clear();
                foreach (var item in items)
                    Rows.Add(ToRow(item));

                EmptyState.Visibility = Rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }

        private ProductRow ToRow(Item item)
        {
            var categoryName = item.CategoryId.HasValue && _categoryNamesById.TryGetValue(item.CategoryId.Value, out var name)
                ? name
                : "Uncategorized";

            return new ProductRow
            {
                Sku = item.ItemCode,
                Name = item.Name,
                Category = categoryName,
                Stock = item.CurrentStock,
                ReorderLevel = item.ReorderLevel ?? 0,
                UnitCost = item.UnitCost ?? 0
            };
        }

        private async void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddProductDialog(_categories) { XamlRoot = this.XamlRoot };
            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && dialog.Result is not null)
            {
                await App.Data.AddItemAsync(dialog.Result);
                await LoadAsync();
            }
        }
    }

    public class ProductRow
    {
        public string Sku { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Stock { get; set; }
        public decimal ReorderLevel { get; set; }
        public decimal UnitCost { get; set; }

        public string StockDisplay => Stock.ToString("0.##");
        public string CostDisplay => UnitCost.ToString("C");

        public string StatusText => Stock <= 0 ? "Out of Stock" : Stock <= ReorderLevel ? "Low Stock" : "In Stock";

        public SolidColorBrush StatusColor => Stock <= 0
            ? new SolidColorBrush(Color.FromArgb(255, 231, 76, 60))
            : Stock <= ReorderLevel
                ? new SolidColorBrush(Color.FromArgb(255, 245, 166, 35))
                : new SolidColorBrush(Color.FromArgb(255, 46, 204, 113));
    }
}