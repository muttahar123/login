namespace LoginSystem.Application.DTOs;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
}
