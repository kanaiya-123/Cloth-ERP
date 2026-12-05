using Microsoft.EntityFrameworkCore;
using ClothERP.Data;
using ClothERP.DTOs;
using ClothERP.Models;

namespace ClothERP.Services;

public class ProductService(ClothErpDbContext db)
{
    public async Task<PagedResponse<ProductDto>> GetProductsAsync(int page, int pageSize, string search, string category, string status)
    {
        var query = db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(q) || p.Sku.ToLower().Contains(q) || p.Category.ToLower().Contains(q));
        }
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(p => p.Category == category);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(p => p.Status == status);

        var allItems = await query.OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToDto(p)).ToListAsync();
        var total = allItems.Count;
        var items = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new PagedResponse<ProductDto>(true, items, total, page, pageSize);
    }

    public async Task<ApiResponse<ProductDto>> GetProductAsync(int id)
    {
        var p = await db.Products.FindAsync(id);
        return p is null ? new ApiResponse<ProductDto>(false, "Not found.") : new ApiResponse<ProductDto>(true, "OK", MapToDto(p));
    }

    public async Task<ApiResponse<ProductDto>> CreateProductAsync(CreateProductRequest req)
    {
        if (await db.Products.AnyAsync(p => p.Sku.ToLower() == req.Sku.ToLower()))
            return new ApiResponse<ProductDto>(false, $"SKU '{req.Sku}' already exists.");

        var product = new Product
        {
            Sku = req.Sku.Trim().ToUpper(), Name = req.Name.Trim(),
            Category = req.Category, Brand = req.Brand, Color = req.Color, Size = req.Size,
            MrpPrice = req.MrpPrice, SalePrice = req.SalePrice, PurchasePrice = req.PurchasePrice,
            StockQty = req.StockQty, LowStockThreshold = req.LowStockThreshold,
            Unit = req.Unit, GstRate = req.GstRate,
            Description = req.Description, CreatedAt = DateTime.UtcNow
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return new ApiResponse<ProductDto>(true, "Product created.", MapToDto(product));
    }

    public async Task<ApiResponse<ProductDto>> UpdateProductAsync(int id, CreateProductRequest req)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return new ApiResponse<ProductDto>(false, "Not found.");
        p.Name = req.Name; p.Category = req.Category; p.Brand = req.Brand;
        p.Color = req.Color; p.Size = req.Size; p.MrpPrice = req.MrpPrice;
        p.SalePrice = req.SalePrice; p.PurchasePrice = req.PurchasePrice;
        p.StockQty = req.StockQty; p.LowStockThreshold = req.LowStockThreshold;
        p.Unit = req.Unit; p.GstRate = req.GstRate; p.Description = req.Description;
        p.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new ApiResponse<ProductDto>(true, "Product updated.", MapToDto(p));
    }

    public async Task<ApiResponse<object>> DeleteProductAsync(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return new ApiResponse<object>(false, "Not found.");
        db.Products.Remove(p);
        await db.SaveChangesAsync();
        return new ApiResponse<object>(true, "Product deleted.");
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        Id = p.Id, Sku = p.Sku, Name = p.Name, Category = p.Category, Brand = p.Brand,
        Color = p.Color, Size = p.Size, MrpPrice = p.MrpPrice, SalePrice = p.SalePrice,
        PurchasePrice = p.PurchasePrice, StockQty = p.StockQty, LowStockThreshold = p.LowStockThreshold,
        Unit = p.Unit, Status = p.Status, GstRate = p.GstRate, Description = p.Description
    };
}

