using LoginSystem.Application.DTOs;

namespace LoginSystem.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> SignupAsync(SignupDto signupDto);
}
