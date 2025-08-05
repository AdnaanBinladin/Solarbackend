using System.ComponentModel.DataAnnotations.Schema;

namespace Iotbackend2025.Models;

[Table("Users")]
public class User
{
    [Column("user_id")]
    public int UserId { get; set; }

    [Column("username")]
    public string Username { get; set; } = string.Empty;

    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("role")]
    public string Role { get; set; } = "StoreManager";

    // One User has many Stores
    public ICollection<Store> Stores { get; set; } = new List<Store>();
}
