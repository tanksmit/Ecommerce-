using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Order.API.Models;

[Table("OrderAuditLogs")]
public class OrderAuditLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    [MaxLength(100)]
    public string EventName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Details { get; set; } = string.Empty;

    [Required]
    public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
}
