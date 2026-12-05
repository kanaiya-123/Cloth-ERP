using System.ComponentModel.DataAnnotations;

namespace ClothERP.Models;

public class Sale
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [MaxLength(150)]
    public string CustomerName { get; set; } = string.Empty; // snapshot

    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

    [MaxLength(30)]
    public string PaymentMethod { get; set; } = "Cash";

    [MaxLength(30)]
    public string Status { get; set; } = "Confirmed"; // Draft | Confirmed | Cancelled

    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal CgstAmount { get; set; }
    public decimal SgstAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal PaidAmount { get; set; }

    [MaxLength(20)]
    public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid | Partial | Paid | Refunded

    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    public ICollection<PaymentTransaction> Payments { get; set; } = new List<PaymentTransaction>();
}

public class SaleItem
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    [MaxLength(200)]
    public string ProductName { get; set; } = string.Empty; // snapshot

    [MaxLength(30)]
    public string Sku { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Variant { get; set; } = string.Empty; // color/size

    public int Qty { get; set; }
    public decimal Rate { get; set; }
    public decimal Total { get; set; }
    public decimal GstRate { get; set; }
}

