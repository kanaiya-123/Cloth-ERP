using System.ComponentModel.DataAnnotations;

namespace ClothERP.Models;

public class Purchase
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string PoNumber { get; set; } = string.Empty;

    [MaxLength(150)]
    public string SupplierName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string SupplierEmail { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpectedDelivery { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Draft"; // Draft | Confirmed | Received | Cancelled

    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }

    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
}

public class PurchaseItem
{
    public int Id { get; set; }
    public int PurchaseId { get; set; }
    public Purchase Purchase { get; set; } = null!;

    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    [MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Sku { get; set; } = string.Empty;

    public int Qty { get; set; }
    public decimal Rate { get; set; }
    public decimal Total { get; set; }
    public decimal GstRate { get; set; }
}

