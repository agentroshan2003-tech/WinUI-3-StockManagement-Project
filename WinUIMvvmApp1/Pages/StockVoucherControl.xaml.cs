using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinUIMvvmApp1.Models;
using Windows.UI;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class StockVoucherControl : UserControl
    {
        public StockVoucherControl()
        {
            this.InitializeComponent();
        }

        public void Load(string transactionType, List<StockTransaction> transactions, List<Item> items, Warehouse? warehouse, StaffMember? staff)
        {
            CompanyNameText.Text = App.Company.GetCompanyName();
            VoucherSubtitleText.Text = transactionType == "IN" ? "Purchase / Stock In Voucher" : "Sale / Stock Out Voucher";

            var isStockIn = transactionType == "IN";
            TypeText.Text = isStockIn ? "STOCK IN" : "STOCK OUT";
            TypeBadge.Background = new SolidColorBrush(isStockIn
                ? Color.FromArgb(255, 46, 204, 113)
                : Color.FromArgb(255, 231, 76, 60));

            var first = transactions.First();
            DateText.Text = first.Timestamp.ToLocalTime().ToString("dd MMM yyyy, HH:mm");
            ReferenceText.Text = string.IsNullOrWhiteSpace(first.ReferenceNo) ? "-" : first.ReferenceNo;
            WarehouseText.Text = warehouse?.Name ?? "-";
            StaffText.Text = staff?.FullName ?? "-";
            LinkedToText.Text = string.IsNullOrWhiteSpace(first.LinkedTo) ? "-" : first.LinkedTo;
            RemarksText.Text = string.IsNullOrWhiteSpace(first.Remarks) ? "-" : first.Remarks;

            var itemsById = items.ToDictionary(i => i.Id, i => i);
            var lines = new List<VoucherLine>();
            decimal grandTotal = 0;
            var rowNumber = 1;

            foreach (var t in transactions)
            {
                var item = itemsById.TryGetValue(t.ItemId, out var found) ? found : null;
                var total = t.UnitCost.HasValue ? t.UnitCost.Value * t.Quantity : (decimal?)null;
                if (total.HasValue) grandTotal += total.Value;

                lines.Add(new VoucherLine
                {
                    RowNumber = rowNumber++,
                    ItemLabel = item is not null ? $"{item.ItemCode} - {item.Name}" : "(unknown item)",
                    QuantityDisplay = $"{t.Quantity:0.##} {item?.UnitOfMeasure}",
                    UnitCostDisplay = t.UnitCost.HasValue ? t.UnitCost.Value.ToString("C") : "-",
                    TotalDisplay = total.HasValue ? total.Value.ToString("C") : "-"
                });
            }

            LinesControl.ItemsSource = lines;
            GrandTotalText.Text = grandTotal > 0 ? grandTotal.ToString("C") : "-";
        }
    }

    public class VoucherLine
    {
        public int RowNumber { get; set; }
        public string ItemLabel { get; set; } = "";
        public string QuantityDisplay { get; set; } = "";
        public string UnitCostDisplay { get; set; } = "";
        public string TotalDisplay { get; set; } = "";
    }
}