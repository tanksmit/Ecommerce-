namespace Identity.API.DTOs;

public class RefreshTokenDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
}

public class CreateRefreshTokenDto
{
    public int UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class UpdateRefreshTokenDto
{
    public int Id { get; set; }
    public bool IsRevoked { get; set; }
}
