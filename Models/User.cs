using System.ComponentModel.DataAnnotations;

namespace ClothERP.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string EmployeeId { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Role { get; set; } = "SalesStaff"; // Admin | Manager | SalesStaff | PurchaseStaff

    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Branch { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Status { get; set; } = "Active"; // Active | Inactive

    public DateTime JoinedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string Bio { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "Admin";

    public DateTime? UpdatedAt { get; set; }
}

