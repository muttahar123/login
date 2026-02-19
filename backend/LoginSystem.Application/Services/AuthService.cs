using BCrypt.Net;
using LoginSystem.Application.DTOs;
using LoginSystem.Application.Interfaces;
using LoginSystem.Domain.Entities;

namespace LoginSystem.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<AuthResponseDto> SignupAsync(SignupDto signupDto)
    {
        if (await _userRepository.ExistsAsync(signupDto.Email))
        {
            throw new Exception("Email already exists");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(signupDto.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = signupDto.Name,
            Email = signupDto.Email,
            PasswordHash = passwordHash
        };

        await _userRepository.AddAsync(user);

        return new AuthResponseDto
        {
            Token = "dummy-jwt-token-for-" + user.Id, // simplified for now
            Message = "User created successfully",
            UserName = user.Name
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var user = await _userRepository.GetByEmailAsync(loginDto.Email);
        if (user == null)
        {
            throw new Exception("Invalid credentials");
        }

        bool validPassword = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
        if (!validPassword)
        {
            throw new Exception("Invalid credentials");
        }

        return new AuthResponseDto
        {
            Token = "dummy-jwt-token-for-" + user.Id, // simplified for now
            Message = "Login successful",
            UserName = user.Name
        };
    }
}
