using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using WinUIMvvmApp1.Models;
using Windows.UI;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class DashboardPage : Page
    {
        private static readonly SKColor[] CategoryPalette =
        {
            new SKColor(45, 108, 223),
            new SKColor(46, 204, 113),
            new SKColor(245, 166, 35),
            new SKColor(231, 76, 60),
            new SKColor(154, 165, 199),
            new SKColor(26, 43, 92),
        };

        public DashboardPage()
        {
            this.InitializeComponent();
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var items = await App.Data.GetItemsAsync();
            var categories = await App.Data.GetCategoriesAsync();

            TotalItemsText.Text = items.Count.ToString();

            var outOfStock = items.Where(i => i.CurrentStock <= 0).ToList();
            var lowStock = items.Where(i => i.CurrentStock > 0 && i.CurrentStock <= (i.ReorderLevel ?? 0)).ToList();
            var inStock = items.Count - outOfStock.Count - lowStock.Count;

            OutOfStockText.Text = outOfStock.Count.ToString();
            LowStockText.Text = lowStock.Count.ToString();
            InStockText.Text = inStock.ToString();

            var reorderRows = outOfStock.Concat(lowStock)
                .Select(i => new ReorderRow
                {
                    Name = i.Name,
                    RemainingDisplay = $"{i.CurrentStock:0.##} {i.UnitOfMeasure} left",
                    StatusText = i.CurrentStock <= 0 ? "Out of Stock" : "Low Stock",
                    BadgeColor = new SolidColorBrush(i.CurrentStock <= 0
                        ? Color.FromArgb(255, 231, 76, 60)
                        : Color.FromArgb(255, 245, 166, 35))
                })
                .ToList();

            ReorderList.ItemsSource = reorderRows;
            NoReorderText.Visibility = reorderRows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            LoadCategoryChart(items, categories);
            await LoadTrendChartAsync();
        }

        private void LoadCategoryChart(List<Item> items, List<ItemCategory> categories)
        {
            var categoryNamesById = categories.ToDictionary(c => c.Id, c => c.Name);

            var grouped = items
                .GroupBy(i => i.CategoryId.HasValue && categoryNamesById.TryGetValue(i.CategoryId.Value, out var name) ? name : "Uncategorized")
                .Select(g => new { Category = g.Key, TotalStock = g.Sum(i => i.CurrentStock) })
                .Where(g => g.TotalStock > 0)
                .OrderByDescending(g => g.TotalStock)
                .ToList();

            if (grouped.Count == 0)
            {
                CategoryPieChart.Series = Array.Empty<ISeries>();
                NoCategoryDataText.Visibility = Visibility.Visible;
                return;
            }

            NoCategoryDataText.Visibility = Visibility.Collapsed;

            var series = new List<ISeries>();
            for (var i = 0; i < grouped.Count; i++)
            {
                var g = grouped[i];
                series.Add(new PieSeries<double>
                {
                    Name = g.Category,
                    Values = new[] { (double)g.TotalStock },
                    Fill = new SolidColorPaint(CategoryPalette[i % CategoryPalette.Length]),
                    DataLabelsPaint = new SolidColorPaint(new SKColor(60, 60, 60)),
                    DataLabelsSize = 11
                });
            }

            CategoryPieChart.Series = series;
        }

        private async Task LoadTrendChartAsync()
        {
            var since = DateTime.UtcNow.Date.AddDays(-29);
            var transactions = await App.Data.GetStockTransactionsSinceAsync(since);

            var days = Enumerable.Range(0, 30)
                .Select(offset => since.AddDays(offset))
                .ToList();

            var inByDay = days.Select(day => transactions
                    .Where(t => t.TransactionType == "IN" && t.Timestamp.ToLocalTime().Date == day.ToLocalTime().Date)
                    .Sum(t => (double)t.Quantity))
                .ToArray();

            var outByDay = days.Select(day => transactions
                    .Where(t => t.TransactionType == "OUT" && t.Timestamp.ToLocalTime().Date == day.ToLocalTime().Date)
                    .Sum(t => (double)t.Quantity))
                .ToArray();

            if (transactions.Count == 0)
            {
                TrendChart.Series = Array.Empty<ISeries>();
                NoTrendDataText.Visibility = Visibility.Visible;
                return;
            }

            NoTrendDataText.Visibility = Visibility.Collapsed;

            TrendChart.Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "Stock In",
                    Values = inByDay,
                    Stroke = new SolidColorPaint(new SKColor(46, 204, 113), 3),
                    Fill = null,
                    GeometrySize = 4
                },
                new LineSeries<double>
                {
                    Name = "Stock Out",
                    Values = outByDay,
                    Stroke = new SolidColorPaint(new SKColor(231, 76, 60), 3),
                    Fill = null,
                    GeometrySize = 4
                }
            };

            TrendChart.XAxes = new[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Labels = days.Select(d => d.ToString("dd MMM")).ToArray(),
                    LabelsRotation = 45,
                    TextSize = 10
                }
            };
        }
    }

    public class ReorderRow
    {
        public string Name { get; set; } = "";
        public string RemainingDisplay { get; set; } = "";
        public string StatusText { get; set; } = "";
        public SolidColorBrush BadgeColor { get; set; } = new(Color.FromArgb(255, 154, 165, 199));
    }
}