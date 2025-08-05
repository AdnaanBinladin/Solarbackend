using Iotbackend2025.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class Inventory
{
    public int Id { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("store_id")]
    public int StoreId { get; set; }

    [Column("quantity_kg")]
    public double QuantityKg { get; set; }

    public Product? Product { get; set; }
    public Store? Store { get; set; }
}
