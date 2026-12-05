using Microsoft.EntityFrameworkCore;
using ClothERP.Data;
using ClothERP.DTOs;
using ClothERP.Models;

namespace ClothERP.Services;

public class UserService(ClothErpDbContext db)
{
    private static readonly string[] AllowedRoles = ["Manager", "SalesStaff", "PurchaseStaff"];

    public async Task<PagedResponse<UserDto>> GetUsersAsync(int page, int pageSize, string search, string role, string status)
    {
        var query = db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.ToLower();
            query = query.Where(u =>
                u.Name.ToLower().Contains(q) ||
                u.Username.ToLower().Contains(q) ||
                u.Email.ToLower().Contains(q) ||
                u.EmployeeId.ToLower().Contains(q) ||
                u.Branch.ToLower().Contains(q));
        }
        if (!string.IsNullOrWhiteSpace(role)) query = query.Where(u => u.Role == role);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(u => u.Status == status);

        var allItems = await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => MapToDto(u))
            .ToListAsync();
        var total = allItems.Count;
        var items = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResponse<UserDto>(true, items, total, page, pageSize);
    }

    public async Task<ApiResponse<UserDto>> GetUserAsync(int id)
    {
        var u = await db.Users.FindAsync(id);
        return u is null
            ? new ApiResponse<UserDto>(false, "User not found.")
            : new ApiResponse<UserDto>(true, "OK", MapToDto(u));
    }

    public async Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserRequest req, string createdBy)
    {
        if (!AllowedRoles.Contains(req.Role))
            return new ApiResponse<UserDto>(false, "Invalid role.");

        if (await db.Users.AnyAsync(u => u.Username.ToLower() == req.Username.ToLower()))
            return new ApiResponse<UserDto>(false, $"Username '{req.Username}' is already taken.");

        if (await db.Users.AnyAsync(u => u.Email.ToLower() == req.Email.ToLower()))
            return new ApiResponse<UserDto>(false, $"Email '{req.Email}' is already registered.");

        if (req.Password.Length < 6)
            return new ApiResponse<UserDto>(false, "Password must be at least 6 characters.");

        var count = await db.Users.CountAsync();
        var year = DateTime.UtcNow.Year;
        var nameParts = req.Name.Trim().Split(' ');
        var avatar = nameParts.Length > 1
            ? $"{nameParts[0][0]}{nameParts[^1][0]}".ToUpper()
            : req.Name[..Math.Min(2, req.Name.Length)].ToUpper();

        var rolePrefix = req.Role == "Manager" ? "MGR" : req.Role == "SalesStaff" ? "SLS" : "PUR";

        var user = new User
        {
            EmployeeId = $"EMP-{year}-{rolePrefix}-{(count + 1):D3}",
            Name = req.Name.Trim(),
            Username = req.Username.Trim().ToLower(),
            Email = req.Email.Trim().ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Phone = req.Phone ?? "",
            Role = req.Role,
            Department = string.IsNullOrWhiteSpace(req.Department) ? DefaultDept(req.Role) : req.Department,
            Branch = req.Branch ?? "Central Headquarters",
            Status = "Active",
            JoinedDate = DateTime.TryParse(req.JoinedDate, out var jd) ? jd.ToUniversalTime() : DateTime.UtcNow,
            Bio = req.Bio ?? "",
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return new ApiResponse<UserDto>(true, $"User '{user.Name}' created successfully.", MapToDto(user));
    }

    public async Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserRequest req, string updatedBy)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return new ApiResponse<UserDto>(false, "User not found.");

        if (!string.IsNullOrWhiteSpace(req.Username) && req.Username != user.Username)
        {
            if (await db.Users.AnyAsync(u => u.Id != id && u.Username.ToLower() == req.Username.ToLower()))
                return new ApiResponse<UserDto>(false, $"Username '{req.Username}' is taken.");
            user.Username = req.Username.ToLower();
        }
        if (!string.IsNullOrWhiteSpace(req.Email) && req.Email != user.Email)
        {
            if (await db.Users.AnyAsync(u => u.Id != id && u.Email.ToLower() == req.Email.ToLower()))
                return new ApiResponse<UserDto>(false, $"Email '{req.Email}' is already used.");
            user.Email = req.Email.ToLower();
        }
        if (!string.IsNullOrWhiteSpace(req.Name)) user.Name = req.Name.Trim();
        if (!string.IsNullOrWhiteSpace(req.Phone)) user.Phone = req.Phone;
        if (!string.IsNullOrWhiteSpace(req.Role) && AllowedRoles.Contains(req.Role)) user.Role = req.Role;
        if (!string.IsNullOrWhiteSpace(req.Department)) user.Department = req.Department;
        if (!string.IsNullOrWhiteSpace(req.Branch)) user.Branch = req.Branch;
        if (!string.IsNullOrWhiteSpace(req.Bio)) user.Bio = req.Bio;
        if (!string.IsNullOrWhiteSpace(req.JoinedDate) && DateTime.TryParse(req.JoinedDate, out var jd2))
            user.JoinedDate = jd2.ToUniversalTime();
        if (!string.IsNullOrWhiteSpace(req.Password))
        {
            if (req.Password.Length < 6) return new ApiResponse<UserDto>(false, "Password too short.");
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);
        }

        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new ApiResponse<UserDto>(true, "User updated.", MapToDto(user));
    }

    public async Task<ApiResponse<object>> ToggleStatusAsync(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return new ApiResponse<object>(false, "User not found.");
        if (user.Role == "Admin") return new ApiResponse<object>(false, "Admin cannot be deactivated.");

        user.Status = user.Status == "Active" ? "Inactive" : "Active";
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new ApiResponse<object>(true, $"User {user.Status.ToLower()} successfully.", new { status = user.Status });
    }

    public async Task<ApiResponse<object>> ResetPasswordAsync(int id, string newPassword)
    {
        if (newPassword.Length < 6) return new ApiResponse<object>(false, "Password too short.");
        var user = await db.Users.FindAsync(id);
        if (user is null) return new ApiResponse<object>(false, "User not found.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new ApiResponse<object>(true, "Password reset successfully.");
    }

    public async Task<ApiResponse<object>> DeleteUserAsync(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return new ApiResponse<object>(false, "User not found.");
        if (user.Role == "Admin") return new ApiResponse<object>(false, "Admin cannot be deleted.");
        db.Users.Remove(user);
        await db.SaveChangesAsync();
        return new ApiResponse<object>(true, $"User '{user.Name}' deleted.");
    }

    private static string DefaultDept(string role) => role switch
    {
        "Manager" => "Store & Inventory Management",
        "SalesStaff" => "Retail Counter Sales & Billing",
        "PurchaseStaff" => "Procurement & Warehouse Logistics",
        _ => "General Operations"
    };

    private static UserDto MapToDto(User u)
    {
        var nameParts = u.Name.Trim().Split(' ');
        var avatar = nameParts.Length > 1
            ? $"{nameParts[0][0]}{nameParts[^1][0]}".ToUpper()
            : u.Name[..Math.Min(2, u.Name.Length)].ToUpper();
        return new UserDto
        {
            Id = u.Id, EmployeeId = u.EmployeeId, Name = u.Name,
            Username = u.Username, Email = u.Email, Phone = u.Phone,
            Role = u.Role, Department = u.Department, Branch = u.Branch,
            Status = u.Status, JoinedDate = u.JoinedDate.ToString("yyyy-MM-dd"),
            Bio = u.Bio, Avatar = avatar,
            CreatedBy = u.CreatedBy, CreatedAt = u.CreatedAt.ToString("yyyy-MM-dd")
        };
    }
}

