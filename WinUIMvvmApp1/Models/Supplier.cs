using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace WinUIMvvmApp1.Models
{
    [Table("suppliers")]
    public class Supplier : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("contact_number")]
        public string? ContactNumber { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("address")]
        public string? Address { get; set; }

        [Column("status")]
        public string Status { get; set; } = "active";
    }
}