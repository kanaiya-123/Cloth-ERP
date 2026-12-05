using System.ComponentModel.DataAnnotations;

namespace ClothERP.Models;

public class PaymentTransaction
{
    public int Id { get; set; }

    public int InvoiceId { get; set; }
    public Sale Invoice { get; set; } = null!;

    [Required, MaxLength(60)]
    public string OrderId { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string TransactionReference { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string PaymentProvider { get; set; } = "Cash"; // Cash | Cashfree | AuraPay

    [Required, MaxLength(30)]
    public string PaymentMethod { get; set; } = "Cash"; // Cash | Cashfree | UPI_QR

    public decimal Amount { get; set; }

    [Required, MaxLength(10)]
    public string Currency { get; set; } = "INR";

    [MaxLength(40)]
    public string? UTR { get; set; }

    [MaxLength(80)]
    public string? GatewayTransactionId { get; set; }

    [Required, MaxLength(20)]
    public string PaymentStatus { get; set; } = "Pending"; // Pending | Paid | Failed | Refunded

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? VerifiedAt { get; set; }

    [MaxLength(300)]
    public string? FailureReason { get; set; }

    [MaxLength(500)]
    public string? RawGatewayReference { get; set; }

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";

    public ICollection<PaymentLog> Logs { get; set; } = new List<PaymentLog>();
    public ICollection<RefundTransaction> Refunds { get; set; } = new List<RefundTransaction>();
}

public class PaymentLog
{
    public int Id { get; set; }

    public int PaymentTransactionId { get; set; }
    public PaymentTransaction PaymentTransaction { get; set; } = null!;

    [Required, MaxLength(50)]
    public string EventType { get; set; } = string.Empty;

    [MaxLength(20)]
    public string PreviousStatus { get; set; } = string.Empty;

    [MaxLength(20)]
    public string NewStatus { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ProviderEventId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class RefundTransaction
{
    public int Id { get; set; }

    public int PaymentTransactionId { get; set; }
    public PaymentTransaction PaymentTransaction { get; set; } = null!;

    [Required, MaxLength(80)]
    public string RefundReference { get; set; } = string.Empty;

    public decimal RefundAmount { get; set; }

    [Required, MaxLength(20)]
    public string RefundStatus { get; set; } = "Pending"; // Pending | Completed | Failed

    [MaxLength(300)]
    public string RefundReason { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}
