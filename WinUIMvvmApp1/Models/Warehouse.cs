using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace WinUIMvvmApp1.Models
{
    [Table("warehouses")]
    public class Warehouse : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("address")]
        public string? Address { get; set; }

        [Column("capacity_note")]
        public string? CapacityNote { get; set; }

        [Column("reorder_threshold_pct")]
        public int ReorderThresholdPct { get; set; } = 20;
    }
}