using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace WinUIMvvmApp1.Models
{
    [Table("staff_members")]
    public class StaffMember : BaseModel
    {
        [PrimaryKey("id", false)]
        public Guid Id { get; set; }

        [Column("staff_code")]
        public string StaffCode { get; set; } = "";

        [Column("full_name")]
        public string FullName { get; set; } = "";

        [Column("contact_number")]
        public string? ContactNumber { get; set; }

        [Column("assigned_shift")]
        public string? AssignedShift { get; set; }

        [Column("role")]
        public string? Role { get; set; }

        [Column("status")]
        public string Status { get; set; } = "active";
    }
}