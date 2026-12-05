using System.ComponentModel.DataAnnotations;

namespace ClothERP.DTOs;

public class CreateCashPaymentRequest
{
    public int InvoiceId { get; set; }
    [Range(0.01, 99999999)]
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
}

public class CreateGatewayPaymentRequest
{
    public int InvoiceId { get; set; }
    [Range(0.01, 99999999)]
    public decimal Amount { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerEmail { get; set; }
    public string? Notes { get; set; }
}

public class SubmitUtrRequest
{
    [Required, MaxLength(40)]
    public string Utr { get; set; } = string.Empty;
}

public class VerifySettlementRequest
{
    [Required, MaxLength(40)]
    public string Utr { get; set; } = string.Empty;
    [Range(0.01, 99999999)]
    public decimal VerifiedAmount { get; set; }
    public string? GatewayTransactionId { get; set; }
    public string? Notes { get; set; }
}

public class MarkFailedRequest
{
    [Required, MaxLength(300)]
    public string Reason { get; set; } = "Payment failed or expired.";
}

public class GatewayWebhookRequest
{
    [Required]
    public string OrderId { get; set; } = string.Empty;
    [Required]
    public string Status { get; set; } = string.Empty; // PAID | FAILED
    public decimal Amount { get; set; }
    public string? Utr { get; set; }
    public string? GatewayTransactionId { get; set; }
    public string? ProviderEventId { get; set; }
    public string? FailureReason { get; set; }
    public string? Signature { get; set; }
}

public class InitiateRefundRequest
{
    [Range(0.01, 99999999)]
    public decimal RefundAmount { get; set; }
    [Required, MaxLength(300)]
    public string RefundReason { get; set; } = string.Empty;
    public bool ProviderConfirmed { get; set; }
    public string? ProviderRefundReference { get; set; }
}

public class PaymentTransactionDto
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal InvoiceGrandTotal { get; set; }
    public string InvoicePaymentStatus { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public string TransactionReference { get; set; } = string.Empty;
    public string PaymentProvider { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public string? UTR { get; set; }
    public string? GatewayTransactionId { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? FailureReason { get; set; }
    public string? DynamicUpiUri { get; set; }
    public string? UpiId { get; set; }
    public string RefundStatus { get; set; } = "None";
    public decimal RefundedAmount { get; set; }
    public List<PaymentLogDto> Logs { get; set; } = new();
    public List<RefundTransactionDto> Refunds { get; set; } = new();
}

public class PaymentLogDto
{
    public int Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ProviderEventId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RefundTransactionDto
{
    public int Id { get; set; }
    public string RefundReference { get; set; } = string.Empty;
    public decimal RefundAmount { get; set; }
    public string RefundStatus { get; set; } = string.Empty;
    public string RefundReason { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class PaymentReportDto
{
    public decimal TotalCashCollections { get; set; }
    public decimal TotalCashfreeCollections { get; set; }
    public decimal TotalUpiCollections { get; set; }
    public decimal TotalSuccessfulAmount { get; set; }
    public int SuccessfulCount { get; set; }
    public int PendingCount { get; set; }
    public int FailedCount { get; set; }
    public decimal TotalRefundedAmount { get; set; }
    public List<DailyPaymentSummaryDto> DailySummary { get; set; } = new();
    public List<MonthlyPaymentSummaryDto> MonthlySummary { get; set; } = new();
    public List<InvoicePaymentSummaryDto> InvoiceHistory { get; set; } = new();
}

public class DailyPaymentSummaryDto
{
    public string Date { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalAmount { get; set; }
}

public class MonthlyPaymentSummaryDto
{
    public string Month { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalAmount { get; set; }
}

public class InvoicePaymentSummaryDto
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal GrandTotal { get; set; }
    public decimal PaidAmount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public int TransactionCount { get; set; }
}
