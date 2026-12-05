using System.ComponentModel.DataAnnotations;

namespace ClothERP.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string Sku { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Color { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Size { get; set; } = string.Empty;

    public decimal MrpPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; } = 10;

    [MaxLength(20)]
    public string Unit { get; set; } = "PCS";

    [MaxLength(20)]
    public string Status { get; set; } = "Active";

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public decimal GstRate { get; set; } = 5m; // GST %

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

