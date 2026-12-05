using Microsoft.EntityFrameworkCore;
using ClothERP.Data;
using ClothERP.DTOs;
using ClothERP.Models;

namespace ClothERP.Services;

public class PurchaseService(ClothErpDbContext db)
{
    public async Task<PagedResponse<PurchaseDto>> GetPurchasesAsync(int page, int pageSize, string search, string status)
    {
        var query = db.Purchases.Include(p => p.Items).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.ToLower();
            query = query.Where(p => p.PoNumber.ToLower().Contains(q) || p.SupplierName.ToLower().Contains(q));
        }
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(p => p.Status == status);
        var allItems = await query.OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToDto(p)).ToListAsync();
        var total = allItems.Count;
        var items = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new PagedResponse<PurchaseDto>(true, items, total, page, pageSize);
    }

    public async Task<ApiResponse<PurchaseDto>> GetPurchaseAsync(int id)
    {
        var p = await db.Purchases.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        return p is null ? new ApiResponse<PurchaseDto>(false, "Not found.") : new ApiResponse<PurchaseDto>(true, "OK", MapToDto(p));
    }

    public async Task<ApiResponse<PurchaseDto>> CreatePurchaseAsync(CreatePurchaseRequest req, string createdBy)
    {
        var count = await db.Purchases.CountAsync();
        var year = DateTime.UtcNow.Year;
        var poNum = $"PO-{year}-{(count + 1):D5}";

        decimal subtotal = req.Items.Sum(i => i.Qty * i.Rate);
        decimal taxable = subtotal - req.Discount;
        decimal tax = req.Items.Sum(i => i.Qty * i.Rate * (i.GstRate / 100m));

        var purchase = new Purchase
        {
            PoNumber = poNum,
            SupplierName = req.SupplierName,
            SupplierEmail = req.SupplierEmail,
            ExpectedDelivery = DateTime.TryParse(req.ExpectedDelivery, out var ed) ? ed.ToUniversalTime() : null,
            Discount = req.Discount,
            Subtotal = subtotal,
            TaxAmount = tax,
            GrandTotal = subtotal - req.Discount + tax,
            Notes = req.Notes,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow,
            Items = req.Items.Select(i => new PurchaseItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Sku = i.Sku,
                Qty = i.Qty,
                Rate = i.Rate,
                Total = i.Qty * i.Rate,
                GstRate = i.GstRate
            }).ToList()
        };

        db.Purchases.Add(purchase);
        await db.SaveChangesAsync();
        return new ApiResponse<PurchaseDto>(true, $"PO {poNum} created.", MapToDto(purchase));
    }

    public async Task<ApiResponse<object>> ReceivePurchaseAsync(int id)
    {
        var p = await db.Purchases.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return new ApiResponse<object>(false, "Not found.");
        if (p.Status == "Received") return new ApiResponse<object>(false, "Already received.");

        p.Status = "Received";
        p.UpdatedAt = DateTime.UtcNow;

        foreach (var item in p.Items.Where(i => i.ProductId.HasValue))
        {
            var product = await db.Products.FindAsync(item.ProductId!.Value);
            if (product != null) product.StockQty += item.Qty;
        }

        await db.SaveChangesAsync();
        return new ApiResponse<object>(true, "Purchase received and stock updated.");
    }

    private static PurchaseDto MapToDto(Purchase p) => new()
    {
        Id = p.Id, PoNumber = p.PoNumber, SupplierName = p.SupplierName,
        PurchaseDate = p.PurchaseDate.ToString("yyyy-MM-dd"),
        ExpectedDelivery = p.ExpectedDelivery?.ToString("yyyy-MM-dd"),
        Status = p.Status, Subtotal = p.Subtotal, Discount = p.Discount,
        TaxAmount = p.TaxAmount, GrandTotal = p.GrandTotal, CreatedBy = p.CreatedBy,
        Items = p.Items.Select(i => new PurchaseItemDto
        {
            Id = i.Id, ProductName = i.ProductName, Sku = i.Sku,
            Qty = i.Qty, Rate = i.Rate, Total = i.Total, GstRate = i.GstRate
        }).ToList()
    };
}

