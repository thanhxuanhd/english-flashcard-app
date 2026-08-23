using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EnglishFlashcard.Domain.Entities;
using EnglishFlashcard.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Services;

public sealed class AuthService(
    FlashcardDbContext db,
    IConfiguration configuration,
    IPasswordHasher<User> passwordHasher) : IAuthService
{
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        string email = request.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password) ||
            string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return null;
        }
        
        if (await db.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            return null;
        }

        User user = new() { Id = Guid.NewGuid(), Email = email, DisplayName = request.DisplayName.Trim() };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return CreateResponse(user);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        string email = request.Email.Trim().ToLowerInvariant();
        User? user = await db.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken);
        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }
        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(User user)
    {
        string key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        string issuer = configuration["Jwt:Issuer"] ?? "EnglishFlashcard.Api";
        SigningCredentials credentials = new(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        Claim[] claims = [new(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Role, "user")];
        JwtSecurityToken token = new(issuer, issuer, claims, expires: DateTime.UtcNow.AddHours(2), signingCredentials: credentials);
        return new AuthResponse(user.Id, user.Email, user.DisplayName, new JwtSecurityTokenHandler().WriteToken(token));
    }
}
