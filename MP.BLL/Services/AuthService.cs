using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MP.BLL.Interfaces;
using MP.Common.DTO.Auth;
using MP.DAL.Data;
using MP.DAL.Models;
using MP.Common.DTO.User;
using MP.Common.Templates;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using OQS.BLL.Mapping;
using System.Buffers.Text;

namespace MP.BLL.Services;

public class AuthService : IAuthService
{
    private const string BaseUrl = "AppConfig:BaseUrl";

    private readonly MpDbContext _context;
    private readonly IConfiguration _config;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailService _emailService;

    public AuthService(
        MpDbContext context,
        IConfiguration config,
        ICurrentUserService currentUserService,
        IEmailService emailService)
    {
        _context = context;
        _config = config;
        _currentUserService = currentUserService;
        _emailService = emailService;
    }

    public async Task<UserDto> RegisterAsync(UserRegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Lastname) 
            || string.IsNullOrWhiteSpace(dto.Firstname))
        {
            throw new ArgumentException("Name cannot be empty.");
        }


        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new ArgumentException("Username and password cannot be empty.");
        }

        if (dto.Password.Length < 5)
        {
            throw new ArgumentException("Password must be at least 5 characters long.");
        }

        var trimUsername = dto.Username.Trim().ToLower();
        var trimEmail = dto.Email.Trim().ToLower();

        var isExistName = await _context.Users.FirstOrDefaultAsync(u => u.Username == trimUsername);
        var isExistEmail = await _context.Users.FirstOrDefaultAsync(u => u.Email == trimEmail);

        if (isExistName != null)
        {
            throw new InvalidOperationException($"That username is already taken.");
        }

        if (isExistEmail != null)
        {
            throw new InvalidOperationException($"That email is already taken.");
        }

        var confirmationToken = new Guid();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Lastname = dto.Lastname.Trim(),
            Firstname = dto.Firstname.Trim(),
            Middlename = dto.Middlename.Trim() ?? string.Empty,
            Username = trimUsername,
            Email = trimEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            IsEmailConfirmed = false,
            EmailConfirmToken = confirmationToken,
            EmailConfirmTokenExpires = DateTime.UtcNow.AddMinutes(20)
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var baseUrl = GetBaseUrl();
        var (subject, body) = AuthEmails.GetConfirm(user.Username, baseUrl, user.Id, confirmationToken);

        await _emailService.SendEmailAsync(user.Email, subject, body);

        return UserMap.ToDto(user);
    }

    public async Task ConfirmEmailAsync(Guid userId, Guid token)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }

        if (user.IsEmailConfirmed)
        {
            throw new InvalidOperationException("Email is already confirmed.");
        }

        if (user.EmailConfirmToken != token)
        {
            throw new ArgumentException("Invalid confirmation token.");
        }

        if (user.EmailConfirmTokenExpires < DateTime.UtcNow)
        {
            user.EmailConfirmToken = null;
            user.EmailConfirmTokenExpires = null;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            throw new InvalidOperationException("Confirmation token has expired. Please request a new one.");
        }

        user.IsEmailConfirmed = true;
        user.EmailConfirmToken = null;
        user.EmailConfirmTokenExpires = null;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task ResendConfirmEmailAsync(ResendConfirmationDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            throw new ArgumentException("Email is required.");
        }

        var trimEmail = dto.Email.Trim().ToLower();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == trimEmail);

        if (user == null || user.IsEmailConfirmed)
        {
            return;
        }

        var newConfirmationToken = new Guid();

        user.EmailConfirmToken = newConfirmationToken;
        user.EmailConfirmTokenExpires = DateTime.UtcNow.AddMinutes(20);

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        var baseUrl = GetBaseUrl();
        var (subject, body) = AuthEmails.GetResendConfirm(user.Username, baseUrl, user.Id, newConfirmationToken);

        await _emailService.SendEmailAsync(user.Email, subject, body);
    }

    public async Task<TokenResponseDto> LoginAsync(UserLoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new ArgumentException("Username and password cannot be empty.");
        }

        var trimUserName = dto.Username.Trim().ToLower();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == trimUserName);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        if (!user.IsEmailConfirmed)
        {
            throw new UnauthorizedAccessException("Please confirm your email address before logging in. Check your inbox.");
        }

        var accessToken = GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
        };
    }

    public async Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var principal = GetPrincipalFromExpiredToken(dto.AccessToken);
        var userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdStr, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid token claims.");
        }

        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            throw new UnauthorizedAccessException("User not found.");
        }

        if (user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException("Invalid or expired refresh token. Please login again.");
        }

        var newAccessToken = GenerateJwtToken(user);
        var newRefreshToken = GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return new TokenResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }

    public async Task ChangePasswordAsync(ChangePasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 5)
        {
            throw new ArgumentException("New password must be at least 5 characters long.");
        }

        var currentUserId = _currentUserService.UserId;

        var user = await _context.Users.FindAsync(currentUserId)
            ?? throw new UnauthorizedAccessException("User not found.");

        if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash))
        {
            throw new ArgumentException("Wrong old password.");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        var (subject, body) = AuthEmails.GetPasswordChanged(user.Username);

        await _emailService.SendEmailAsync(user.Email, subject, body);
    }

    private string GenerateJwtToken(User user)
    {
        var key = _config["JwtSettings:Key"] ?? throw new InvalidOperationException("JWT Secret Key is missing.");
        var issuer = _config["JwtSettings:Issuer"] ?? "Mp";
        var audience = _config["JwtSettings:Audience"] ?? "MpUsers";

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(randomNumber);
    }

    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var key = _config["JwtSettings:Key"] ?? throw new InvalidOperationException("JWT Secret Key is missing.");

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidAudience = _config["JwtSettings:Audience"] ?? "MpUsers",
            ValidateIssuer = true,
            ValidIssuer = _config["JwtSettings:Issuer"] ?? "Mp",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ValidateLifetime = false
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

        if (securityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new UnauthorizedAccessException("Invalid token signature.");
        }

        return principal;
    }

    private string GetBaseUrl()
    {
        return _config[BaseUrl]
            ?? throw new InvalidOperationException("Base URL is missing in configuration.");
    }
}
