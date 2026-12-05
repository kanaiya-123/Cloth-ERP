namespace ClothERP.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Color { get; set; } = "";
    public string Size { get; set; } = "";
    public decimal MrpPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; }
    public string Unit { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal GstRate { get; set; }
    public string Description { get; set; } = "";
}

public class CreateProductRequest
{
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Color { get; set; } = "";
    public string Size { get; set; } = "";
    public decimal MrpPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; } = 10;
    public string Unit { get; set; } = "PCS";
    public decimal GstRate { get; set; } = 5;
    public string Description { get; set; } = "";
}

