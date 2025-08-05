using System.ComponentModel.DataAnnotations.Schema;

namespace Iotbackend2025.Models;

[Table("Stores")]
public class Store
{

    [Column("store_id")]
    public int StoreId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    // Add UserId foreign key
    public int UserId { get; set; }

    // Navigation property: Store belongs to one User
    public User? User { get; set; }

    // One Store can have many Inventories
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
}
