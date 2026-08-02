using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace WinUIMvvmApp1.Models
{
    [Table("items")]
    public class Item : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("item_code")]
        public string ItemCode { get; set; } = "";

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("category_id")]
        public Guid? CategoryId { get; set; }

        [Column("unit_of_measure")]
        public string UnitOfMeasure { get; set; } = "";

        [Column("brand_model")]
        public string? BrandModel { get; set; }

        [Column("reorder_level")]
        public decimal? ReorderLevel { get; set; }

        [Column("unit_cost")]
        public decimal? UnitCost { get; set; }

        [Column("selling_price")]
        public decimal? SellingPrice { get; set; }

        [Column("current_stock")]
        public decimal CurrentStock { get; set; }

        [Column("assigned_warehouse_id")]
        public Guid? AssignedWarehouseId { get; set; }

        [Column("status")]
        public string Status { get; set; } = "active";

        [Column("barcode")]
        public string? Barcode { get; set; }

        [Column("photo_url")]
        public string? PhotoUrl { get; set; }
    }
}