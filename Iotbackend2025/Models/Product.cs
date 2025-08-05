using System.ComponentModel.DataAnnotations.Schema;

namespace Iotbackend2025.Models;

[Table("Products")]
public class Product
{
    [Column("product_id")]
    public int ProductId { get; set; }

    public string Name { get; set; } = string.Empty;

    [Column("unit")]
    public string Unit { get; set; } = string.Empty;

    [Column("threshold")]
    public int Threshold { get; set; }

    // Optional: If you want to see which inventories/transfer reference this product
    public ICollection<Inventory>? Inventories { get; set; }
    public ICollection<Transfer>? Transfers { get; set; }
}
