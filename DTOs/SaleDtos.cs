namespace ClothERP.DTOs;

public class SaleItemRequest
{
    public int? ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Variant { get; set; } = "";
    public int Qty { get; set; }
    public decimal Rate { get; set; }
    public decimal GstRate { get; set; } = 5;
}

public class CreateSaleRequest
{
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string PaymentMethod { get; set; } = "Cash";
    public decimal Discount { get; set; }
    public string Notes { get; set; } = "";
    public List<SaleItemRequest> Items { get; set; } = new();
}

public class SaleDto
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string InvoiceDate { get; set; } = "";
    public string PaymentMethod { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal CgstAmount { get; set; }
    public decimal SgstAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public string CreatedBy { get; set; } = "";
    public List<SaleItemDto> Items { get; set; } = new();
}

public class SaleItemDto
{
    public int Id { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Variant { get; set; } = "";
    public int Qty { get; set; }
    public decimal Rate { get; set; }
    public decimal Total { get; set; }
    public decimal GstRate { get; set; }
}

