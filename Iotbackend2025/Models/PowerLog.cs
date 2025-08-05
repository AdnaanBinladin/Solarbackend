using System.ComponentModel.DataAnnotations.Schema;

namespace Iotbackend2025.Models;

[Table("PowerLogs")]
public class PowerLog
{
    [Column("id")]
    public int Id { get; set; }

    [Column("store_id")]
    public int StoreId { get; set; }

    [Column("voltage")]
    public double Voltage { get; set; }

    [Column("solar_input")]
    public double SolarInput { get; set; }

    [Column("current_draw")]
    public double CurrentDraw { get; set; }

    [Column("timestamp")]
    public DateTime Timestamp { get; set; }
}
