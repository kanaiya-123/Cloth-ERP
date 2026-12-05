namespace ClothERP.DTOs;

public record LoginRequest(string Identifier, string Password, bool RememberMe = false);
public record LoginResponse(string Token, string Name, string Username, string Email, string Role, string Branch, string Avatar);

