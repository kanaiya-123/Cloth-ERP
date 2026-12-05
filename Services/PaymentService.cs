using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ClothERP.Data;
using ClothERP.DTOs;
using ClothERP.Models;

namespace ClothERP.Services;

public class PaymentService(ClothErpDbContext db, IConfiguration config)
{
    private static readonly Regex UtrRegex = new(@"^(?=.*\d)[A-Za-z0-9]{6,22}$", RegexOptions.Compiled);

    private string AuraPayUpiId =>
        Environment.GetEnvironmentVariable("AURAPAY_UPI_ID")
        ?? config["Payments:AuraPay:UpiId"]
        ?? "clotherp@upi";

    private string AuraPayPayeeName =>
        Environment.GetEnvironmentVariable("AURAPAY_PAYEE_NAME")
        ?? config["Payments:AuraPay:PayeeName"]
        ?? "CLOTHERP Apparel Industries";

    private string AuraPayWebhookSecret =>
        Environment.GetEnvironmentVariable("AURAPAY_WEBHOOK_SECRET")
        ?? config["Payments:AuraPay:WebhookSecret"]
        ?? "CHANGE_ME_IN_ENV_AURAPAY_SECRET";

    private string CashfreeWebhookSecret =>
        Environment.GetEnvironmentVariable("CASHFREE_WEBHOOK_SECRET")
        ?? config["Payments:Cashfree:WebhookSecret"]
        ?? "CHANGE_ME_IN_ENV_CASHFREE_SECRET";

    public static string BuildUpiUri(string upiId, string payeeName, decimal amount, string orderId, string note)
    {
        var cleanVpa = (upiId ?? "clotherp@upi").Trim();
        var safeName = Regex.Replace((payeeName ?? "CLOTHERP").Replace("&", "and"), @"[^a-zA-Z0-9 ]", "");
        safeName = Regex.Replace(safeName, @"\s+", " ").Trim();
        var cleanName = Uri.EscapeDataString(string.IsNullOrEmpty(safeName) ? "CLOTHERP" : safeName);
        var cleanAmount = amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        var txnRef = Uri.EscapeDataString(orderId);
        var cleanNote = Uri.EscapeDataString(string.IsNullOrWhiteSpace(note) ? $"Pay {orderId}" : note);
        // Crucial: do NOT percent-encode '@' in pa=
        return $"upi://pay?pa={cleanVpa}&pn={cleanName}&am={cleanAmount}&tr={txnRef}&tn={cleanNote}&cu=INR&mode=00";
    }

    private static string ComputeHmacSha256(string payload, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static void RecalculateInvoicePaymentState(Sale invoice, IEnumerable<PaymentTransaction> allTxns)
    {
        var paid = allTxns
            .Where(t => t.PaymentStatus == "Paid")
            .Sum(t => t.Amount);

        var refunded = allTxns
            .SelectMany(t => t.Refunds)
            .Where(r => r.RefundStatus == "Completed")
            .Sum(r => r.RefundAmount);

        var netPaid = Math.Max(0m, paid - refunded);
        invoice.PaidAmount = netPaid;

        if (refunded > 0 && netPaid == 0)
            invoice.PaymentStatus = "Refunded";
        else if (netPaid >= invoice.GrandTotal && invoice.GrandTotal > 0)
            invoice.PaymentStatus = "Paid";
        else if (netPaid > 0)
            invoice.PaymentStatus = "Partial";
        else
            invoice.PaymentStatus = "Unpaid";

        invoice.UpdatedAt = DateTime.UtcNow;
    }

    private static PaymentTransactionDto MapDto(PaymentTransaction p, string? upiId = null)
    {
        var completedRefunds = p.Refunds.Where(r => r.RefundStatus == "Completed").Sum(r => r.RefundAmount);
        var hasPendingRefund = p.Refunds.Any(r => r.RefundStatus == "Pending");
        var refundStatus = completedRefunds >= p.Amount && p.Amount > 0
            ? "Refunded"
            : completedRefunds > 0
                ? "Partial Refund"
                : hasPendingRefund
                    ? "Refund Pending"
                    : "None";

        return new PaymentTransactionDto
        {
            Id = p.Id,
            InvoiceId = p.InvoiceId,
            InvoiceNumber = p.Invoice?.InvoiceNumber ?? $"INV-{p.InvoiceId}",
            CustomerName = p.Invoice?.CustomerName ?? "Customer",
            InvoiceGrandTotal = p.Invoice?.GrandTotal ?? 0m,
            InvoicePaymentStatus = p.Invoice?.PaymentStatus ?? "Unpaid",
            OrderId = p.OrderId,
            TransactionReference = p.TransactionReference,
            PaymentProvider = p.PaymentProvider,
            PaymentMethod = p.PaymentMethod,
            Amount = p.Amount,
            Currency = p.Currency,
            UTR = p.UTR,
            GatewayTransactionId = p.GatewayTransactionId,
            PaymentStatus = p.PaymentStatus,
            PaymentDate = p.PaymentDate,
            CreatedAt = p.CreatedAt,
            VerifiedAt = p.VerifiedAt,
            FailureReason = p.FailureReason,
            DynamicUpiUri = p.PaymentProvider == "AuraPay" ? p.RawGatewayReference : null,
            UpiId = p.PaymentProvider == "AuraPay" ? upiId : null,
            RefundStatus = refundStatus,
            RefundedAmount = completedRefunds,
            Logs = p.Logs.OrderByDescending(l => l.CreatedAt).Select(l => new PaymentLogDto
            {
                Id = l.Id,
                EventType = l.EventType,
                PreviousStatus = l.PreviousStatus,
                NewStatus = l.NewStatus,
                Description = l.Description,
                ProviderEventId = l.ProviderEventId,
                CreatedAt = l.CreatedAt
            }).ToList(),
            Refunds = p.Refunds.OrderByDescending(r => r.CreatedAt).Select(r => new RefundTransactionDto
            {
                Id = r.Id,
                RefundReference = r.RefundReference,
                RefundAmount = r.RefundAmount,
                RefundStatus = r.RefundStatus,
                RefundReason = r.RefundReason,
                CreatedAt = r.CreatedAt,
                CompletedAt = r.CompletedAt
            }).ToList()
        };
    }

    public async Task<ApiResponse<PaymentTransactionDto>> RecordCashPaymentAsync(CreateCashPaymentRequest req, string user)
    {
        if (req.Amount <= 0) return new ApiResponse<PaymentTransactionDto>(false, "Amount must be greater than zero.");

        await using var dbTx = await db.Database.BeginTransactionAsync();
        var invoice = await db.Sales.Include(s => s.Payments).ThenInclude(p => p.Refunds)
            .FirstOrDefaultAsync(s => s.Id == req.InvoiceId);
        if (invoice is null) return new ApiResponse<PaymentTransactionDto>(false, "Sales invoice not found.");

        var now = DateTime.UtcNow;
        var orderId = $"CASH-{invoice.Id}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString()[^6..]}";
        var txnRef = $"TXN-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";

        var tx = new PaymentTransaction
        {
            InvoiceId = invoice.Id,
            OrderId = orderId,
            TransactionReference = txnRef,
            PaymentProvider = "Cash",
            PaymentMethod = "Cash",
            Amount = req.Amount,
            Currency = "INR",
            PaymentStatus = "Paid",
            PaymentDate = now,
            CreatedAt = now,
            VerifiedAt = now,
            CreatedBy = user,
            RawGatewayReference = req.Notes
        };
        tx.Logs.Add(new PaymentLog
        {
            EventType = "CASH_PAYMENT_RECORDED",
            PreviousStatus = "None",
            NewStatus = "Paid",
            Description = $"Cash payment of INR {req.Amount:0.00} recorded by {user}. {req.Notes}".Trim(),
            CreatedAt = now
        });

        db.PaymentTransactions.Add(tx);
        await db.SaveChangesAsync();

        var allTxns = await db.PaymentTransactions.Include(p => p.Refunds)
            .Where(p => p.InvoiceId == invoice.Id).ToListAsync();
        RecalculateInvoicePaymentState(invoice, allTxns);
        await db.SaveChangesAsync();
        await dbTx.CommitAsync();

        tx.Invoice = invoice;
        return new ApiResponse<PaymentTransactionDto>(true, "Cash payment recorded in SQL Server.", MapDto(tx));
    }

    public async Task<ApiResponse<PaymentTransactionDto>> CreateAuraPayOrderAsync(CreateGatewayPaymentRequest req, string user)
    {
        if (req.Amount <= 0) return new ApiResponse<PaymentTransactionDto>(false, "Amount must be greater than zero.");

        await using var dbTx = await db.Database.BeginTransactionAsync();
        var invoice = await db.Sales.FirstOrDefaultAsync(s => s.Id == req.InvoiceId);
        if (invoice is null) return new ApiResponse<PaymentTransactionDto>(false, "Sales invoice not found.");

        // Micro-offset concurrency slot allocation for simultaneous pending UPI amounts
        var pendingAmounts = await db.PaymentTransactions
            .Where(p => p.PaymentProvider == "AuraPay" && p.PaymentStatus == "Pending")
            .Select(p => p.Amount)
            .ToListAsync();
        var used = pendingAmounts.Select(a => a.ToString("0.00")).ToHashSet();

        var finalAmount = Math.Round(req.Amount, 2);
        var offset = 0;
        while (used.Contains(finalAmount.ToString("0.00")) && offset < 50)
        {
            offset++;
            finalAmount = Math.Round(req.Amount + offset * 0.01m, 2);
        }

        var now = DateTime.UtcNow;
        var orderId = $"AURA-{invoice.Id}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString()[^6..]}-{Random.Shared.Next(100, 999)}";
        var txnRef = $"TXN-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";
        var upiUri = BuildUpiUri(AuraPayUpiId, AuraPayPayeeName, finalAmount, orderId, $"Invoice {invoice.InvoiceNumber}");

        var tx = new PaymentTransaction
        {
            InvoiceId = invoice.Id,
            OrderId = orderId,
            TransactionReference = txnRef,
            PaymentProvider = "AuraPay",
            PaymentMethod = "UPI_QR",
            Amount = finalAmount,
            Currency = "INR",
            PaymentStatus = "Pending",
            PaymentDate = now,
            CreatedAt = now,
            CreatedBy = user,
            RawGatewayReference = upiUri
        };
        tx.Logs.Add(new PaymentLog
        {
            EventType = "AURAPAY_ORDER_CREATED",
            PreviousStatus = "None",
            NewStatus = "Pending",
            Description = $"Dynamic AuraPay UPI QR order {orderId} created for INR {finalAmount:0.00}.",
            CreatedAt = now
        });

        db.PaymentTransactions.Add(tx);
        await db.SaveChangesAsync();
        await dbTx.CommitAsync();

        tx.Invoice = invoice;
        return new ApiResponse<PaymentTransactionDto>(true, "AuraPay UPI QR order created.", MapDto(tx, AuraPayUpiId));
    }

    public async Task<ApiResponse<PaymentTransactionDto>> CreateCashfreeOrderAsync(CreateGatewayPaymentRequest req, string user)
    {
        if (req.Amount <= 0) return new ApiResponse<PaymentTransactionDto>(false, "Amount must be greater than zero.");

        await using var dbTx = await db.Database.BeginTransactionAsync();
        var invoice = await db.Sales.FirstOrDefaultAsync(s => s.Id == req.InvoiceId);
        if (invoice is null) return new ApiResponse<PaymentTransactionDto>(false, "Sales invoice not found.");

        var now = DateTime.UtcNow;
        var orderId = $"CF-{invoice.Id}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString()[^6..]}-{Random.Shared.Next(100, 999)}";
        var txnRef = $"TXN-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}";

        var tx = new PaymentTransaction
        {
            InvoiceId = invoice.Id,
            OrderId = orderId,
            TransactionReference = txnRef,
            PaymentProvider = "Cashfree",
            PaymentMethod = "Cashfree",
            Amount = Math.Round(req.Amount, 2),
            Currency = "INR",
            PaymentStatus = "Pending",
            PaymentDate = now,
            CreatedAt = now,
            CreatedBy = user,
            RawGatewayReference = $"cashfree_session_{orderId}"
        };
        tx.Logs.Add(new PaymentLog
        {
            EventType = "CASHFREE_ORDER_CREATED",
            PreviousStatus = "None",
            NewStatus = "Pending",
            Description = $"Cashfree payment session {orderId} created for INR {tx.Amount:0.00}.",
            CreatedAt = now
        });

        db.PaymentTransactions.Add(tx);
        await db.SaveChangesAsync();
        await dbTx.CommitAsync();

        tx.Invoice = invoice;
        return new ApiResponse<PaymentTransactionDto>(true, "Cashfree payment session created.", MapDto(tx));
    }

    public async Task<ApiResponse<PaymentTransactionDto>> SubmitAuraPayUtrAsync(int id, SubmitUtrRequest req, string user)
    {
        var utr = (req.Utr ?? string.Empty).Trim().ToUpperInvariant();
        if (!UtrRegex.IsMatch(utr))
            return new ApiResponse<PaymentTransactionDto>(false, "Invalid UTR format. Must be 6-22 alphanumeric characters containing digits.");

        await using var dbTx = await db.Database.BeginTransactionAsync();
        var tx = await db.PaymentTransactions.Include(p => p.Invoice).Include(p => p.Logs).Include(p => p.Refunds)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (tx is null) return new ApiResponse<PaymentTransactionDto>(false, "Payment transaction not found.");
        if (tx.PaymentStatus == "Paid")
            return new ApiResponse<PaymentTransactionDto>(false, "Transaction is already settled as Paid.");

        var duplicateUtr = await db.PaymentTransactions.AnyAsync(p => p.UTR == utr && p.Id != id);
        if (duplicateUtr)
            return new ApiResponse<PaymentTransactionDto>(false, "Duplicate UTR detected. This UTR is already linked to another transaction.");

        tx.UTR = utr;
        tx.UpdatedAt = DateTime.UtcNow;
        tx.Logs.Add(new PaymentLog
        {
            EventType = "UTR_SUBMITTED_PENDING_VERIFICATION",
            PreviousStatus = tx.PaymentStatus,
            NewStatus = tx.PaymentStatus, // Never mark Paid from frontend UTR submission alone!
            Description = $"UTR {utr} submitted by {user}. Awaiting server-side bank-credit / webhook verification.",
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        await dbTx.CommitAsync();
        return new ApiResponse<PaymentTransactionDto>(true, "UTR recorded. Awaiting trusted server-side settlement verification.", MapDto(tx, AuraPayUpiId));
    }

    public async Task<ApiResponse<PaymentTransactionDto>> VerifySettlementAsync(int id, VerifySettlementRequest req, string user)
    {
        var utr = (req.Utr ?? string.Empty).Trim().ToUpperInvariant();
        if (!UtrRegex.IsMatch(utr))
            return new ApiResponse<PaymentTransactionDto>(false, "Invalid UTR format.");

        await using var dbTx = await db.Database.BeginTransactionAsync();
        var tx = await db.PaymentTransactions.Include(p => p.Invoice).Include(p => p.Logs).Include(p => p.Refunds)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (tx is null) return new ApiResponse<PaymentTransactionDto>(false, "Payment transaction not found.");
        if (tx.PaymentStatus == "Paid")
            return new ApiResponse<PaymentTransactionDto>(false, "Transaction is already verified and Paid.");
        if (Math.Round(req.VerifiedAmount, 2) != Math.Round(tx.Amount, 2))
            return new ApiResponse<PaymentTransactionDto>(false, $"Amount mismatch. Expected INR {tx.Amount:0.00}, got INR {req.VerifiedAmount:0.00}.");

        var duplicateUtr = await db.PaymentTransactions.AnyAsync(p => p.UTR == utr && p.Id != id);
        if (duplicateUtr)
            return new ApiResponse<PaymentTransactionDto>(false, "Duplicate UTR detected. Replay prevented.");

        var prev = tx.PaymentStatus;
        var now = DateTime.UtcNow;
        tx.UTR = utr;
        tx.GatewayTransactionId = string.IsNullOrWhiteSpace(req.GatewayTransactionId) ? $"GW-{utr}" : req.GatewayTransactionId.Trim();
        tx.PaymentStatus = "Paid";
        tx.VerifiedAt = now;
        tx.UpdatedAt = now;
        tx.FailureReason = null;

        tx.Logs.Add(new PaymentLog
        {
            EventType = "SETTLEMENT_VERIFIED",
            PreviousStatus = prev,
            NewStatus = "Paid",
            Description = $"Server-side settlement verified by {user} with UTR {utr} for INR {tx.Amount:0.00}. {req.Notes}".Trim(),
            CreatedAt = now
        });

        var allTxns = await db.PaymentTransactions.Include(p => p.Refunds)
            .Where(p => p.InvoiceId == tx.InvoiceId).ToListAsync();
        RecalculateInvoicePaymentState(tx.Invoice, allTxns);

        await db.SaveChangesAsync();
        await dbTx.CommitAsync();
        return new ApiResponse<PaymentTransactionDto>(true, "Payment verified and invoice updated in SQL Server.", MapDto(tx, AuraPayUpiId));
    }

    public async Task<ApiResponse<PaymentTransactionDto>> MarkFailedAsync(int id, MarkFailedRequest req, string user)
    {
        await using var dbTx = await db.Database.BeginTransactionAsync();
        var tx = await db.PaymentTransactions.Include(p => p.Invoice).Include(p => p.Logs).Include(p => p.Refunds)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (tx is null) return new ApiResponse<PaymentTransactionDto>(false, "Payment transaction not found.");
        if (tx.PaymentStatus == "Paid")
            return new ApiResponse<PaymentTransactionDto>(false, "Cannot mark an already Paid transaction as Failed.");

        var prev = tx.PaymentStatus;
        tx.PaymentStatus = "Failed";
        tx.FailureReason = req.Reason;
        tx.UpdatedAt = DateTime.UtcNow;
        tx.Logs.Add(new PaymentLog
        {
            EventType = "PAYMENT_FAILED",
            PreviousStatus = prev,
            NewStatus = "Failed",
            Description = $"Marked Failed by {user}: {req.Reason}",
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        await dbTx.CommitAsync();
        return new ApiResponse<PaymentTransactionDto>(true, "Payment marked as Failed.", MapDto(tx, AuraPayUpiId));
    }

    public async Task<ApiResponse<PaymentTransactionDto>> ProcessWebhookAsync(string provider, GatewayWebhookRequest req, string? headerSignature)
    {
        var secret = provider == "Cashfree" ? CashfreeWebhookSecret : AuraPayWebhookSecret;
        var sig = headerSignature ?? req.Signature ?? string.Empty;
        var canonical = $"{req.OrderId}|{req.Status}|{req.Amount:0.00}|{req.Utr ?? ""}";
        var expectedSig = ComputeHmacSha256(canonical, secret);

        if (string.IsNullOrWhiteSpace(sig) || !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(sig.ToLowerInvariant()),
                Encoding.UTF8.GetBytes(expectedSig)))
        {
            return new ApiResponse<PaymentTransactionDto>(false, "Invalid webhook signature.");
        }

        // Idempotent event check
        if (!string.IsNullOrWhiteSpace(req.ProviderEventId))
        {
            var seen = await db.PaymentLogs.AnyAsync(l => l.ProviderEventId == req.ProviderEventId);
            if (seen)
            {
                var existing = await db.PaymentTransactions.Include(p => p.Invoice).Include(p => p.Logs).Include(p => p.Refunds)
                    .FirstOrDefaultAsync(p => p.OrderId == req.OrderId);
                return existing is not null
                    ? new ApiResponse<PaymentTransactionDto>(true, "Duplicate webhook event ignored (idempotent).", MapDto(existing, AuraPayUpiId))
                    : new ApiResponse<PaymentTransactionDto>(false, "Duplicate webhook event.");
            }
        }

        await using var dbTx = await db.Database.BeginTransactionAsync();
        var tx = await db.PaymentTransactions.Include(p => p.Invoice).Include(p => p.Logs).Include(p => p.Refunds)
            .FirstOrDefaultAsync(p => p.OrderId == req.OrderId && p.PaymentProvider == provider);
        if (tx is null) return new ApiResponse<PaymentTransactionDto>(false, "OrderId not found.");

        if (tx.PaymentStatus == "Paid")
            return new ApiResponse<PaymentTransactionDto>(true, "Order already Paid (idempotent).", MapDto(tx, AuraPayUpiId));

        var prev = tx.PaymentStatus;
        var now = DateTime.UtcNow;

        if (req.Status.Equals("PAID", StringComparison.OrdinalIgnoreCase))
        {
            if (Math.Round(req.Amount, 2) != Math.Round(tx.Amount, 2))
                return new ApiResponse<PaymentTransactionDto>(false, "Webhook amount mismatch.");

            if (!string.IsNullOrWhiteSpace(req.Utr))
            {
                var utr = req.Utr.Trim().ToUpperInvariant();
                var dup = await db.PaymentTransactions.AnyAsync(p => p.UTR == utr && p.Id != tx.Id);
                if (dup) return new ApiResponse<PaymentTransactionDto>(false, "Duplicate UTR in webhook.");
                tx.UTR = utr;
            }

            tx.GatewayTransactionId = req.GatewayTransactionId ?? tx.GatewayTransactionId;
            tx.PaymentStatus = "Paid";
            tx.VerifiedAt = now;
            tx.UpdatedAt = now;
            tx.Logs.Add(new PaymentLog
            {
                EventType = $"{provider.ToUpperInvariant()}_WEBHOOK_PAID",
                PreviousStatus = prev,
                NewStatus = "Paid",
                Description = $"Verified {provider} webhook settled INR {tx.Amount:0.00}.",
                ProviderEventId = req.ProviderEventId,
                CreatedAt = now
            });

            var allTxns = await db.PaymentTransactions.Include(p => p.Refunds)
                .Where(p => p.InvoiceId == tx.InvoiceId).ToListAsync();
            RecalculateInvoicePaymentState(tx.Invoice, allTxns);
        }
        else
        {
            tx.PaymentStatus = "Failed";
            tx.FailureReason = req.FailureReason ?? $"{provider} reported payment failure.";
            tx.UpdatedAt = now;
            tx.Logs.Add(new PaymentLog
            {
                EventType = $"{provider.ToUpperInvariant()}_WEBHOOK_FAILED",
                PreviousStatus = prev,
                NewStatus = "Failed",
                Description = tx.FailureReason,
                ProviderEventId = req.ProviderEventId,
                CreatedAt = now
            });
        }

        await db.SaveChangesAsync();
        await dbTx.CommitAsync();
        return new ApiResponse<PaymentTransactionDto>(true, "Webhook processed.", MapDto(tx, AuraPayUpiId));
    }

    public async Task<ApiResponse<PaymentTransactionDto>> InitiateRefundAsync(int id, InitiateRefundRequest req, string user)
    {
        await using var dbTx = await db.Database.BeginTransactionAsync();
        var tx = await db.PaymentTransactions.Include(p => p.Invoice).Include(p => p.Logs).Include(p => p.Refunds)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (tx is null) return new ApiResponse<PaymentTransactionDto>(false, "Transaction not found.");
        if (tx.PaymentStatus != "Paid" && tx.PaymentStatus != "Refunded")
            return new ApiResponse<PaymentTransactionDto>(false, "Only Paid transactions can be refunded.");

        var alreadyRefunded = tx.Refunds.Where(r => r.RefundStatus == "Completed").Sum(r => r.RefundAmount);
        var remaining = tx.Amount - alreadyRefunded;
        if (req.RefundAmount <= 0 || req.RefundAmount > remaining)
            return new ApiResponse<PaymentTransactionDto>(false, $"Refund amount must be between 0.01 and INR {remaining:0.00}.");

        var isCash = tx.PaymentProvider == "Cash";
        var confirmed = isCash || req.ProviderConfirmed;
        var now = DateTime.UtcNow;

        var refund = new RefundTransaction
        {
            PaymentTransactionId = tx.Id,
            RefundReference = string.IsNullOrWhiteSpace(req.ProviderRefundReference)
                ? $"REF-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}"
                : req.ProviderRefundReference.Trim(),
            RefundAmount = Math.Round(req.RefundAmount, 2),
            RefundStatus = confirmed ? "Completed" : "Pending",
            RefundReason = req.RefundReason.Trim(),
            CreatedAt = now,
            CompletedAt = confirmed ? now : null
        };
        tx.Refunds.Add(refund);

        var prev = tx.PaymentStatus;
        if (confirmed && (alreadyRefunded + refund.RefundAmount) >= tx.Amount)
            tx.PaymentStatus = "Refunded";
        tx.UpdatedAt = now;

        tx.Logs.Add(new PaymentLog
        {
            EventType = confirmed ? "REFUND_COMPLETED" : "REFUND_INITIATED_PENDING",
            PreviousStatus = prev,
            NewStatus = tx.PaymentStatus,
            Description = $"Refund {refund.RefundReference} of INR {refund.RefundAmount:0.00} ({refund.RefundStatus}) by {user}: {refund.RefundReason}",
            CreatedAt = now
        });

        var allTxns = await db.PaymentTransactions.Include(p => p.Refunds)
            .Where(p => p.InvoiceId == tx.InvoiceId).ToListAsync();
        RecalculateInvoicePaymentState(tx.Invoice, allTxns);

        await db.SaveChangesAsync();
        await dbTx.CommitAsync();
        return new ApiResponse<PaymentTransactionDto>(true,
            confirmed ? "Refund completed and recorded in SQL Server." : "Refund initiated and marked Pending awaiting provider confirmation.",
            MapDto(tx, AuraPayUpiId));
    }

    public async Task<PagedResponse<PaymentTransactionDto>> GetTransactionsAsync(
        int page = 1, int pageSize = 20, string provider = "", string status = "",
        string dateFilter = "", DateTime? fromDate = null, DateTime? toDate = null, string search = "")
    {
        var q = db.PaymentTransactions
            .Include(p => p.Invoice)
            .Include(p => p.Logs)
            .Include(p => p.Refunds)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(provider))
            q = q.Where(p => p.PaymentProvider == provider);
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(p => p.PaymentStatus == status);

        var today = DateTime.UtcNow.Date;
        if (dateFilter.Equals("today", StringComparison.OrdinalIgnoreCase))
            q = q.Where(p => p.PaymentDate >= today);
        else if (dateFilter.Equals("month", StringComparison.OrdinalIgnoreCase))
            q = q.Where(p => p.PaymentDate >= new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc));
        else
        {
            if (fromDate.HasValue) q = q.Where(p => p.PaymentDate >= fromDate.Value.Date);
            if (toDate.HasValue) q = q.Where(p => p.PaymentDate < toDate.Value.Date.AddDays(1));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(p =>
                p.OrderId.ToLower().Contains(s) ||
                p.TransactionReference.ToLower().Contains(s) ||
                (p.UTR != null && p.UTR.ToLower().Contains(s)) ||
                p.Invoice.InvoiceNumber.ToLower().Contains(s) ||
                p.Invoice.CustomerName.ToLower().Contains(s));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResponse<PaymentTransactionDto>(true, items.Select(p => MapDto(p, AuraPayUpiId)).ToList(), total, page, pageSize);
    }

    public async Task<PaymentTransactionDto?> GetTransactionByIdAsync(int id)
    {
        var p = await db.PaymentTransactions
            .Include(x => x.Invoice)
            .Include(x => x.Logs)
            .Include(x => x.Refunds)
            .FirstOrDefaultAsync(x => x.Id == id);
        return p is null ? null : MapDto(p, AuraPayUpiId);
    }

    public async Task<List<PaymentTransactionDto>> GetByInvoiceAsync(int invoiceId)
    {
        var list = await db.PaymentTransactions
            .Include(x => x.Invoice).Include(x => x.Logs).Include(x => x.Refunds)
            .Where(x => x.InvoiceId == invoiceId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync();
        return list.Select(x => MapDto(x, AuraPayUpiId)).ToList();
    }

    public async Task<PaymentReportDto> GetReportsAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var q = db.PaymentTransactions.Include(p => p.Refunds).AsQueryable();
        if (fromDate.HasValue) q = q.Where(p => p.PaymentDate >= fromDate.Value.Date);
        if (toDate.HasValue) q = q.Where(p => p.PaymentDate < toDate.Value.Date.AddDays(1));

        var all = await q.ToListAsync();
        var paid = all.Where(p => p.PaymentStatus == "Paid" || p.PaymentStatus == "Refunded").ToList();

        var report = new PaymentReportDto
        {
            TotalCashCollections = paid.Where(p => p.PaymentProvider == "Cash").Sum(p => p.Amount),
            TotalCashfreeCollections = paid.Where(p => p.PaymentProvider == "Cashfree").Sum(p => p.Amount),
            TotalUpiCollections = paid.Where(p => p.PaymentProvider == "AuraPay").Sum(p => p.Amount),
            TotalSuccessfulAmount = paid.Sum(p => p.Amount),
            SuccessfulCount = all.Count(p => p.PaymentStatus == "Paid"),
            PendingCount = all.Count(p => p.PaymentStatus == "Pending"),
            FailedCount = all.Count(p => p.PaymentStatus == "Failed"),
            TotalRefundedAmount = all.SelectMany(p => p.Refunds).Where(r => r.RefundStatus == "Completed").Sum(r => r.RefundAmount),
            DailySummary = paid.GroupBy(p => p.PaymentDate.ToString("yyyy-MM-dd"))
                .OrderByDescending(g => g.Key).Take(14)
                .Select(g => new DailyPaymentSummaryDto { Date = g.Key, Count = g.Count(), TotalAmount = g.Sum(x => x.Amount) }).ToList(),
            MonthlySummary = paid.GroupBy(p => p.PaymentDate.ToString("yyyy-MM"))
                .OrderByDescending(g => g.Key).Take(12)
                .Select(g => new MonthlyPaymentSummaryDto { Month = g.Key, Count = g.Count(), TotalAmount = g.Sum(x => x.Amount) }).ToList(),
            InvoiceHistory = await db.Sales.Include(s => s.Payments)
                .OrderByDescending(s => s.InvoiceDate).Take(25)
                .Select(s => new InvoicePaymentSummaryDto
                {
                    InvoiceId = s.Id,
                    InvoiceNumber = s.InvoiceNumber,
                    CustomerName = s.CustomerName,
                    GrandTotal = s.GrandTotal,
                    PaidAmount = s.PaidAmount,
                    PaymentStatus = s.PaymentStatus,
                    TransactionCount = s.Payments.Count
                }).ToListAsync()
        };

        return report;
    }
}
