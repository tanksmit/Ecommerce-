namespace Order.API.DTOs;

public class OrderAuditLogDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime LoggedAt { get; set; }
}

public class CreateOrderAuditLogDto
{
    public int OrderId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}

public class UpdateOrderAuditLogDto
{
    public int Id { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}
