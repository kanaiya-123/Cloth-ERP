using System.ComponentModel.DataAnnotations;

namespace ClothERP.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string CustomerCode { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ContactPerson { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Mobile { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Gstin { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Pan { get; set; } = string.Empty;

    [MaxLength(30)]
    public string CustomerType { get; set; } = "Retail"; // Retail | Wholesale | Distributor

    [MaxLength(20)]
    public string Status { get; set; } = "Active";

    [MaxLength(30)]
    public string PaymentTerms { get; set; } = string.Empty;

    public decimal CreditLimit { get; set; }
    public int CreditDays { get; set; }

    [MaxLength(30)]
    public string DefaultPaymentMethod { get; set; } = "Cash";

    // Billing Address (flat)
    [MaxLength(200)]
    public string BillingAddressLine1 { get; set; } = string.Empty;

    [MaxLength(200)]
    public string BillingAddressLine2 { get; set; } = string.Empty;

    [MaxLength(60)]
    public string BillingCity { get; set; } = string.Empty;

    [MaxLength(60)]
    public string BillingState { get; set; } = string.Empty;

    [MaxLength(10)]
    public string BillingPincode { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

