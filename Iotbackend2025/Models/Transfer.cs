using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Iotbackend2025.Models
{
    [Table("Transfers")]
    public class Transfer
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("from_store_id")]
        public int FromStoreId { get; set; }

        [Required]
        [Column("to_store_id")]
        public int ToStoreId { get; set; }

        [Required]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Required]
        [Column("quantity")]
        public double Quantity { get; set; }

        [Required]
        [Column("timestamp")]
        public DateTime Timestamp { get; set; }

        // Navigation properties
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        [ForeignKey("FromStoreId")]
        public Store? FromStore { get; set; }

        [ForeignKey("ToStoreId")]
        public Store? ToStore { get; set; }
    }
}
