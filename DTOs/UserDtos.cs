namespace ClothERP.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string EmployeeId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Role { get; set; } = "";
    public string Department { get; set; } = "";
    public string Branch { get; set; } = "";
    public string Status { get; set; } = "";
    public string JoinedDate { get; set; } = "";
    public string Bio { get; set; } = "";
    public string Avatar { get; set; } = "";
    public string CreatedBy { get; set; } = "";
    public string CreatedAt { get; set; } = "";
}

public class CreateUserRequest
{
    public string Name { get; set; } = "";
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Role { get; set; } = "";
    public string Department { get; set; } = "";
    public string Branch { get; set; } = "";
    public string JoinedDate { get; set; } = "";
    public string Bio { get; set; } = "";
}

public class UpdateUserRequest
{
    public string? Name { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Phone { get; set; }
    public string? Role { get; set; }
    public string? Department { get; set; }
    public string? Branch { get; set; }
    public string? JoinedDate { get; set; }
    public string? Bio { get; set; }
}

public class ResetPasswordRequest
{
    public string NewPassword { get; set; } = "";
}

