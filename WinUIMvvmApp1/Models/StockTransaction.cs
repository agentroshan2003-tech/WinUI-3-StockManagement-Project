using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace WinUIMvvmApp1.Models
{
    [Table("stock_transactions")]
    public class StockTransaction : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Column("item_id")]
        public Guid ItemId { get; set; }

        [Column("warehouse_id")]
        public Guid? WarehouseId { get; set; }

        [Column("staff_id")]
        public Guid? StaffId { get; set; }

        [Column("transaction_type")]
        public string TransactionType { get; set; } = "IN";

        [Column("quantity")]
        public decimal Quantity { get; set; }

        [Column("unit_cost")]
        public decimal? UnitCost { get; set; }

        [Column("reference_no")]
        public string? ReferenceNo { get; set; }

        [Column("linked_to")]
        public string? LinkedTo { get; set; }

        [Column("remarks")]
        public string? Remarks { get; set; }

        [Column("approved")]
        public bool Approved { get; set; } = true;
    }
}