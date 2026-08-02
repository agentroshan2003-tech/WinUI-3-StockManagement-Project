using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace WinUIMvvmApp1.Models
{
    [Table("item_categories")]
    public class ItemCategory : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";
    }
}