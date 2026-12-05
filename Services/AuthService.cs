using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ClothERP.Data;
using ClothERP.DTOs;
using ClothERP.Models;

namespace ClothERP.Services;

public class AuthService(ClothErpDbContext db, IConfiguration config)
{
    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest req)
    {
        var identifier = req.Identifier.Trim().ToLower();
        var user = await db.Users.FirstOrDefaultAsync(u =>
            (u.Username.ToLower() == identifier || u.Email.ToLower() == identifier) &&
            u.Status == "Active");

        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return new ApiResponse<LoginResponse>(false, "Invalid credentials.");

        var token = GenerateJwt(user);
        var nameParts = user.Name.Trim().Split(' ');
        var avatar = nameParts.Length > 1
            ? $"{nameParts[0][0]}{nameParts[^1][0]}".ToUpper()
            : user.Name[..Math.Min(2, user.Name.Length)].ToUpper();

        return new ApiResponse<LoginResponse>(true, "Login successful.",
            new LoginResponse(token, user.Name, user.Username, user.Email, user.Role, user.Branch, avatar));
    }

    private string GenerateJwt(User user)
    {
        var jwtKey = config["Jwt:Key"] ?? "ClothERP_SuperSecret_JWT_Key_2024!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("username", user.Username),
            new Claim("branch", user.Branch)
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"] ?? "ClothERP",
            audience: config["Jwt:Audience"] ?? "ClothERP",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

