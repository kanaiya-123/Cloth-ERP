using Microsoft.EntityFrameworkCore;
using ClothERP.Data;
using ClothERP.DTOs;
using ClothERP.Models;

namespace ClothERP.Services;

public class SaleService(ClothErpDbContext db)
{
    public async Task<PagedResponse<SaleDto>> GetSalesAsync(int page, int pageSize, string search, string status)
    {
        var query = db.Sales.Include(s => s.Items).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.ToLower();
            query = query.Where(s => s.InvoiceNumber.ToLower().Contains(q) || s.CustomerName.ToLower().Contains(q));
        }
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(s => s.Status == status);
        var allItems = await query.OrderByDescending(s => s.CreatedAt)
            .Select(s => MapToDto(s)).ToListAsync();
        var total = allItems.Count;
        var items = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new PagedResponse<SaleDto>(true, items, total, page, pageSize);
    }

    public async Task<ApiResponse<SaleDto>> GetSaleAsync(int id)
    {
        var s = await db.Sales.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        return s is null ? new ApiResponse<SaleDto>(false, "Not found.") : new ApiResponse<SaleDto>(true, "OK", MapToDto(s));
    }

    public async Task<ApiResponse<SaleDto>> CreateSaleAsync(CreateSaleRequest req, string createdBy)
    {
        if (!req.Items.Any()) return new ApiResponse<SaleDto>(false, "At least one item required.");

        var year = DateTime.UtcNow.Year;
        var count = await db.Sales.CountAsync();
        var inv = $"INV-{year}-{(count + 1):D5}";

        decimal subtotal = req.Items.Sum(i => i.Qty * i.Rate);
        decimal taxable = Math.Max(0, subtotal - req.Discount);
        decimal cgst = taxable * 0.025m;
        decimal sgst = taxable * 0.025m;

        var sale = new Sale
        {
            InvoiceNumber = inv,
            CustomerId = req.CustomerId,
            CustomerName = req.CustomerName,
            PaymentMethod = req.PaymentMethod,
            Discount = req.Discount,
            Subtotal = subtotal,
            TaxableAmount = taxable,
            CgstAmount = cgst,
            SgstAmount = sgst,
            GrandTotal = taxable + cgst + sgst,
            Notes = req.Notes,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow,
            Items = req.Items.Select(i => new SaleItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Sku = i.Sku,
                Variant = i.Variant,
                Qty = i.Qty,
                Rate = i.Rate,
                Total = i.Qty * i.Rate,
                GstRate = i.GstRate
            }).ToList()
        };

        db.Sales.Add(sale);

        // Update stock
        foreach (var item in req.Items.Where(i => i.ProductId.HasValue))
        {
            var product = await db.Products.FindAsync(item.ProductId!.Value);
            if (product != null) product.StockQty -= item.Qty;
        }

        await db.SaveChangesAsync();
        return new ApiResponse<SaleDto>(true, $"Invoice {inv} created.", MapToDto(sale));
    }

    public async Task<ApiResponse<object>> CancelSaleAsync(int id)
    {
        var s = await db.Sales.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (s is null) return new ApiResponse<object>(false, "Not found.");
        if (s.Status == "Cancelled") return new ApiResponse<object>(false, "Already cancelled.");

        s.Status = "Cancelled";
        s.UpdatedAt = DateTime.UtcNow;

        foreach (var item in s.Items.Where(i => i.ProductId.HasValue))
        {
            var product = await db.Products.FindAsync(item.ProductId!.Value);
            if (product != null) product.StockQty += item.Qty;
        }

        await db.SaveChangesAsync();
        return new ApiResponse<object>(true, "Sale cancelled and stock restored.");
    }

    private static SaleDto MapToDto(Sale s) => new()
    {
        Id = s.Id, InvoiceNumber = s.InvoiceNumber, CustomerName = s.CustomerName,
        InvoiceDate = s.InvoiceDate.ToString("yyyy-MM-dd"), PaymentMethod = s.PaymentMethod,
        Status = s.Status, Subtotal = s.Subtotal, Discount = s.Discount,
        TaxableAmount = s.TaxableAmount, CgstAmount = s.CgstAmount, SgstAmount = s.SgstAmount,
        GrandTotal = s.GrandTotal, CreatedBy = s.CreatedBy,
        Items = s.Items.Select(i => new SaleItemDto
        {
            Id = i.Id, ProductName = i.ProductName, Sku = i.Sku, Variant = i.Variant,
            Qty = i.Qty, Rate = i.Rate, Total = i.Total, GstRate = i.GstRate
        }).ToList()
    };
}

