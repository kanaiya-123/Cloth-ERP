namespace ClothERP.DTOs;

public class PurchaseItemRequest
{
    public int? ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public int Qty { get; set; }
    public decimal Rate { get; set; }
    public decimal GstRate { get; set; } = 5;
}

public class CreatePurchaseRequest
{
    public string SupplierName { get; set; } = "";
    public string SupplierEmail { get; set; } = "";
    public string? ExpectedDelivery { get; set; }
    public decimal Discount { get; set; }
    public string Notes { get; set; } = "";
    public List<PurchaseItemRequest> Items { get; set; } = new();
}

public class PurchaseDto
{
    public int Id { get; set; }
    public string PoNumber { get; set; } = "";
    public string SupplierName { get; set; } = "";
    public string PurchaseDate { get; set; } = "";
    public string? ExpectedDelivery { get; set; }
    public string Status { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public string CreatedBy { get; set; } = "";
    public List<PurchaseItemDto> Items { get; set; } = new();
}

public class PurchaseItemDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public int Qty { get; set; }
    public decimal Rate { get; set; }
    public decimal Total { get; set; }
    public decimal GstRate { get; set; }
}

