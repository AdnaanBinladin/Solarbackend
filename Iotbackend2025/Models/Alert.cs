using System.ComponentModel.DataAnnotations.Schema;

namespace Iotbackend2025.Models;

[Table("Alerts")]
public class Alert
{
    [Column("id")]
    public int Id { get; set; }

    [Column("store_id")]
    public int StoreId { get; set; }

    [Column("type")]
    public string Type { get; set; } = "info";

    [Column("message")]
    public string Message { get; set; } = string.Empty;

    [Column("timestamp")]
    public DateTime Timestamp { get; set; }
}
