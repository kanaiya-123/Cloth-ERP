using Microsoft.EntityFrameworkCore;
using ClothERP.Models;

namespace ClothERP.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ClothErpDbContext db)
    {
        await SeedUsersAsync(db);
        await SeedCustomersAsync(db);
        await SeedProductsAsync(db);
        await SeedSalesAsync(db);
        await SeedPurchasesAsync(db);
    }

    private static async Task SeedUsersAsync(ClothErpDbContext db)
    {
        var defaultUsers = new List<(string EmpId, string Name, string Username, string Email, string Password, string Phone, string Role, string Dept, string Branch, string Bio)>
        {
            ("EMP-2021-001", "Suresh Singhania", "admin", "admin@clotherp.local", "Admin@123", "+91 98110 99887", "Admin", "Full Access", "Central Headquarters", "Principal ERP Administrator with full system access."),
            ("EMP-2022-002", "Rajesh Mehta", "manager", "manager@clotherp.local", "Manager@123", "+91 98250 44556", "Manager", "Operations", "Surat Flagship Hub", "Operations Manager overseeing retail, inventory, and dispatch approvals."),
            ("EMP-2024-003", "Priya Sharma", "sales", "sales@clotherp.local", "Sales@123", "+91 98765 43210", "SalesStaff", "POS & Billing", "Retail Counter #01", "Senior Sales Staff managing POS & Billing and customer invoicing."),
            ("EMP-2024-004", "Amit Patel", "purchase", "purchase@clotherp.local", "Purchase@123", "+91 98980 77665", "PurchaseStaff", "Suppliers & LR", "Warehouse Logistics Hub", "Purchase Staff managing Suppliers & LR, GRN intake, and inward shipments.")
        };

        var added = false;
        foreach (var u in defaultUsers)
        {
            var existing = await db.Users.FirstOrDefaultAsync(x => x.Username == u.Username);
            if (existing is null)
            {
                db.Users.Add(new User
                {
                    EmployeeId = u.EmpId,
                    Name = u.Name,
                    Username = u.Username,
                    Email = u.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(u.Password),
                    Phone = u.Phone,
                    Role = u.Role,
                    Department = u.Dept,
                    Branch = u.Branch,
                    Status = "Active",
                    JoinedDate = DateTime.UtcNow.AddMonths(-6),
                    Bio = u.Bio,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "System"
                });
                added = true;
            }
            else if (string.IsNullOrWhiteSpace(existing.Department) || existing.Department == "Executive Administration")
            {
                // Keep admin's role/password intact, ensure department reflects access scope cleanly
                if (u.Username == "admin" && existing.Department == "Executive Administration")
                {
                    existing.Department = "Full Access";
                    added = true;
                }
            }
        }

        if (added)
            await db.SaveChangesAsync();
    }

    private static async Task SeedCustomersAsync(ClothErpDbContext db)
    {
        if (await db.Customers.AnyAsync()) return;

        var customers = new List<Customer>
        {
            new()
            {
                CustomerCode = "CUST-0001", Name = "Royal Fashion Boutique", ContactPerson = "Anjali Sharma",
                Mobile = "+91 98200 11223", Email = "orders@royalfashion.in", CustomerType = "Retail",
                Gstin = "27AABCR1234F1Z6", BillingCity = "Mumbai", BillingState = "Maharashtra", BillingAddressLine1 = "Shop 14, Oberoi Shopping Arcade, Linking Road",
                CreditLimit = 100000m, Status = "Active", CreatedOn = DateTime.UtcNow
            },
            new()
            {
                CustomerCode = "CUST-0002", Name = "Trendz Retail", ContactPerson = "Karan Malhotra",
                Mobile = "+91 98111 22334", Email = "accounts@trendzretail.in", CustomerType = "Wholesale",
                Gstin = "24AABCT5678G1Z2", BillingCity = "Surat", BillingState = "Gujarat", BillingAddressLine1 = "Plot 42, Ring Road Textile Market",
                CreditLimit = 250000m, Status = "Active", CreatedOn = DateTime.UtcNow
            },
            new()
            {
                CustomerCode = "CUST-0003", Name = "Surat Garment Hub", ContactPerson = "Vikram Desai",
                Mobile = "+91 98790 33445", Email = "billing@suratgarmenthub.com", CustomerType = "Wholesale",
                Gstin = "24AABCS9012H1Z8", BillingCity = "Surat", BillingState = "Gujarat", BillingAddressLine1 = "Tower B, Millennium Textile Market",
                CreditLimit = 500000m, Status = "Active", CreatedOn = DateTime.UtcNow
            },
            new()
            {
                CustomerCode = "CUST-0004", Name = "Priya Patel", ContactPerson = "Priya Patel",
                Mobile = "+91 97234 55667", Email = "priya.patel@gmail.com", CustomerType = "Retail",
                Gstin = "", BillingCity = "Ahmedabad", BillingState = "Gujarat", BillingAddressLine1 = "12, CG Road, Navrangpura",
                CreditLimit = 25000m, Status = "Active", CreatedOn = DateTime.UtcNow
            }
        };

        db.Customers.AddRange(customers);
        await db.SaveChangesAsync();
    }

    private static async Task SeedProductsAsync(ClothErpDbContext db)
    {
        if (await db.Products.AnyAsync()) return;

        var products = new List<Product>
        {
            new() { Sku = "SH-OXF-BLK-M",  Name = "Men's Cotton Oxford Shirt",       Category = "Shirts",   Brand = "Loom & Thread Co.", Color = "Black",          Size = "M",  MrpPrice = 1199m, SalePrice = 899m,  PurchasePrice = 450m, StockQty = 50, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "100% Oxford Cotton - Black / M" },
            new() { Sku = "SH-OXF-BLK-L",  Name = "Men's Cotton Oxford Shirt",       Category = "Shirts",   Brand = "Loom & Thread Co.", Color = "Black",          Size = "L",  MrpPrice = 1199m, SalePrice = 899m,  PurchasePrice = 450m, StockQty = 45, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "100% Oxford Cotton - Black / L" },
            new() { Sku = "SH-OXF-BLK-XL", Name = "Men's Cotton Oxford Shirt",       Category = "Shirts",   Brand = "Loom & Thread Co.", Color = "Black",          Size = "XL", MrpPrice = 1249m, SalePrice = 949m,  PurchasePrice = 480m, StockQty = 3,  LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "100% Oxford Cotton - Black / XL" },
            new() { Sku = "SH-OXF-WHT-M",  Name = "Men's Cotton Oxford Shirt",       Category = "Shirts",   Brand = "Loom & Thread Co.", Color = "White",          Size = "M",  MrpPrice = 1199m, SalePrice = 899m,  PurchasePrice = 450m, StockQty = 35, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "100% Oxford Cotton - White / M" },
            new() { Sku = "SH-OXF-WHT-L",  Name = "Men's Cotton Oxford Shirt",       Category = "Shirts",   Brand = "Loom & Thread Co.", Color = "White",          Size = "L",  MrpPrice = 1199m, SalePrice = 899m,  PurchasePrice = 450m, StockQty = 28, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "100% Oxford Cotton - White / L" },
            new() { Sku = "SH-OXF-NVY-M",  Name = "Men's Cotton Oxford Shirt",       Category = "Shirts",   Brand = "Loom & Thread Co.", Color = "Navy Blue",      Size = "M",  MrpPrice = 1199m, SalePrice = 899m,  PurchasePrice = 450m, StockQty = 40, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "100% Oxford Cotton - Navy Blue / M" },

            new() { Sku = "JN-STR-NVY-30", Name = "Slim Fit Stretch Denim",          Category = "Jeans",    Brand = "Indigo Edge",       Color = "Navy Blue",      Size = "30", MrpPrice = 1999m, SalePrice = 1499m, PurchasePrice = 650m, StockQty = 32, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "Cotton Lycra Denim (12 Oz) - Navy Blue / 30" },
            new() { Sku = "JN-STR-NVY-32", Name = "Slim Fit Stretch Denim",          Category = "Jeans",    Brand = "Indigo Edge",       Color = "Navy Blue",      Size = "32", MrpPrice = 1999m, SalePrice = 1499m, PurchasePrice = 650m, StockQty = 48, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "Cotton Lycra Denim (12 Oz) - Navy Blue / 32" },
            new() { Sku = "JN-STR-NVY-34", Name = "Slim Fit Stretch Denim",          Category = "Jeans",    Brand = "Indigo Edge",       Color = "Navy Blue",      Size = "34", MrpPrice = 1999m, SalePrice = 1499m, PurchasePrice = 650m, StockQty = 25, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "Cotton Lycra Denim (12 Oz) - Navy Blue / 34" },
            new() { Sku = "JN-STR-BLK-32", Name = "Slim Fit Stretch Denim",          Category = "Jeans",    Brand = "Indigo Edge",       Color = "Black",          Size = "32", MrpPrice = 2099m, SalePrice = 1549m, PurchasePrice = 680m, StockQty = 38, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "Cotton Lycra Denim (12 Oz) - Black / 32" },

            new() { Sku = "KT-SLK-RED-M",  Name = "Women's Embroidered Silk Kurti",  Category = "Kurtis",   Brand = "Royal Silk",        Color = "Crimson Red",    Size = "M",  MrpPrice = 1699m, SalePrice = 1250m, PurchasePrice = 550m, StockQty = 22, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "Pure Chanderi Silk with Zari - Crimson Red / M" },
            new() { Sku = "KT-SLK-RED-L",  Name = "Women's Embroidered Silk Kurti",  Category = "Kurtis",   Brand = "Royal Silk",        Color = "Crimson Red",    Size = "L",  MrpPrice = 1699m, SalePrice = 1250m, PurchasePrice = 550m, StockQty = 18, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "Pure Chanderi Silk with Zari - Crimson Red / L" },
            new() { Sku = "KT-SLK-MST-M",  Name = "Women's Embroidered Silk Kurti",  Category = "Kurtis",   Brand = "Royal Silk",        Color = "Mustard Yellow", Size = "M",  MrpPrice = 1699m, SalePrice = 1250m, PurchasePrice = 550m, StockQty = 30, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "Pure Chanderi Silk with Zari - Mustard Yellow / M" },
            new() { Sku = "KT-SLK-MST-L",  Name = "Women's Embroidered Silk Kurti",  Category = "Kurtis",   Brand = "Royal Silk",        Color = "Mustard Yellow", Size = "L",  MrpPrice = 1699m, SalePrice = 1250m, PurchasePrice = 550m, StockQty = 24, LowStockThreshold = 10, Unit = "PCS", GstRate = 5m,  Description = "Pure Chanderi Silk with Zari - Mustard Yellow / L" },

            new() { Sku = "TS-POL-GRN-M",  Name = "Classic Polo Pique T-Shirt",      Category = "T-Shirts", Brand = "Urban Weave",       Color = "Emerald Green",  Size = "M",  MrpPrice = 999m,  SalePrice = 699m,  PurchasePrice = 300m, StockQty = 60, LowStockThreshold = 15, Unit = "PCS", GstRate = 5m,  Description = "220 GSM Combed Cotton Pique - Emerald Green / M" },
            new() { Sku = "TS-POL-GRN-L",  Name = "Classic Polo Pique T-Shirt",      Category = "T-Shirts", Brand = "Urban Weave",       Color = "Emerald Green",  Size = "L",  MrpPrice = 999m,  SalePrice = 699m,  PurchasePrice = 300m, StockQty = 52, LowStockThreshold = 15, Unit = "PCS", GstRate = 5m,  Description = "220 GSM Combed Cotton Pique - Emerald Green / L" },
            new() { Sku = "TS-POL-BLK-M",  Name = "Classic Polo Pique T-Shirt",      Category = "T-Shirts", Brand = "Urban Weave",       Color = "Black",          Size = "M",  MrpPrice = 999m,  SalePrice = 699m,  PurchasePrice = 300m, StockQty = 75, LowStockThreshold = 15, Unit = "PCS", GstRate = 5m,  Description = "220 GSM Combed Cotton Pique - Black / M" },
            new() { Sku = "TS-POL-BLK-L",  Name = "Classic Polo Pique T-Shirt",      Category = "T-Shirts", Brand = "Urban Weave",       Color = "Black",          Size = "L",  MrpPrice = 999m,  SalePrice = 699m,  PurchasePrice = 300m, StockQty = 64, LowStockThreshold = 15, Unit = "PCS", GstRate = 5m,  Description = "220 GSM Combed Cotton Pique - Black / L" },
            new() { Sku = "TS-POL-WHT-M",  Name = "Classic Polo Pique T-Shirt",      Category = "T-Shirts", Brand = "Urban Weave",       Color = "White",          Size = "M",  MrpPrice = 999m,  SalePrice = 699m,  PurchasePrice = 300m, StockQty = 42, LowStockThreshold = 15, Unit = "PCS", GstRate = 5m,  Description = "220 GSM Combed Cotton Pique - White / M" }
        };

        db.Products.AddRange(products);
        await db.SaveChangesAsync();
    }

    private static async Task SeedSalesAsync(ClothErpDbContext db)
    {
        if (await db.Sales.AnyAsync()) return;

        var cust1 = await db.Customers.FirstOrDefaultAsync(c => c.CustomerCode == "CUST-0001");
        var cust2 = await db.Customers.FirstOrDefaultAsync(c => c.CustomerCode == "CUST-0002");
        var p1 = await db.Products.FirstOrDefaultAsync(p => p.Sku == "SH-OXF-BLK-M");
        var p2 = await db.Products.FirstOrDefaultAsync(p => p.Sku == "KT-SLK-RED-M");
        var p3 = await db.Products.FirstOrDefaultAsync(p => p.Sku == "JN-STR-NVY-32");

        var sale1 = new Sale
        {
            InvoiceNumber = "INV-2026-00001",
            CustomerId = cust1?.Id,
            CustomerName = cust1?.Name ?? "Royal Fashion Boutique",
            InvoiceDate = DateTime.UtcNow.AddDays(-3),
            PaymentMethod = "UPI",
            Status = "Confirmed",
            Subtotal = 25985m,
            Discount = 0m,
            TaxableAmount = 25985m,
            CgstAmount = 649.63m,
            SgstAmount = 649.63m,
            GrandTotal = 27284.26m,
            Notes = "Retail POS billing - Counter #01",
            CreatedBy = "Priya Sharma",
            CreatedAt = DateTime.UtcNow.AddDays(-3),
            Items = new List<SaleItem>
            {
                new() { ProductId = p1?.Id, ProductName = p1?.Name ?? "Men's Cotton Oxford Shirt", Sku = "SH-OXF-BLK-M", Variant = "Black / M", Qty = 15, Rate = 899m, Total = 13485m, GstRate = 5m },
                new() { ProductId = p2?.Id, ProductName = p2?.Name ?? "Women's Embroidered Silk Kurti", Sku = "KT-SLK-RED-M", Variant = "Crimson Red / M", Qty = 10, Rate = 1250m, Total = 12500m, GstRate = 5m }
            }
        };

        var sale2 = new Sale
        {
            InvoiceNumber = "INV-2026-00002",
            CustomerId = cust2?.Id,
            CustomerName = cust2?.Name ?? "Trendz Retail",
            InvoiceDate = DateTime.UtcNow.AddDays(-1),
            PaymentMethod = "Credit",
            Status = "Confirmed",
            Subtotal = 29980m,
            Discount = 1500m,
            TaxableAmount = 28480m,
            CgstAmount = 712m,
            SgstAmount = 712m,
            GrandTotal = 29904m,
            Notes = "Wholesale B2B dispatch - 30-day credit terms",
            CreatedBy = "Priya Sharma",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            Items = new List<SaleItem>
            {
                new() { ProductId = p3?.Id, ProductName = p3?.Name ?? "Slim Fit Stretch Denim", Sku = "JN-STR-NVY-32", Variant = "Navy Blue / 32", Qty = 20, Rate = 1499m, Total = 29980m, GstRate = 5m }
            }
        };

        db.Sales.AddRange(sale1, sale2);
        await db.SaveChangesAsync();
    }

    private static async Task SeedPurchasesAsync(ClothErpDbContext db)
    {
        if (await db.Purchases.AnyAsync()) return;

        var p1 = await db.Products.FirstOrDefaultAsync(p => p.Sku == "KT-SLK-MST-M");
        var p2 = await db.Products.FirstOrDefaultAsync(p => p.Sku == "TS-POL-BLK-M");

        var po1 = new Purchase
        {
            PoNumber = "PO-2026-00001",
            SupplierName = "Surat Silk & Rayon Mills Ltd.",
            SupplierEmail = "dispatch@suratsilk.in",
            PurchaseDate = DateTime.UtcNow.AddDays(-5),
            ExpectedDelivery = DateTime.UtcNow.AddDays(-1),
            Status = "Received",
            Subtotal = 49500m,
            Discount = 1500m,
            TaxAmount = 2400m,
            GrandTotal = 50400m,
            Notes = "LR #LR-88412 • Received at Warehouse Logistics Hub",
            CreatedBy = "Amit Patel",
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            Items = new List<PurchaseItem>
            {
                new() { ProductId = p1?.Id, ProductName = p1?.Name ?? "Women's Embroidered Silk Kurti", Sku = "KT-SLK-MST-M", Qty = 50, Rate = 550m, Total = 27500m, GstRate = 5m },
                new() { ProductId = p2?.Id, ProductName = p2?.Name ?? "Classic Polo Pique T-Shirt", Sku = "TS-POL-BLK-M", Qty = 73, Rate = 300m, Total = 21900m, GstRate = 5m }
            }
        };

        db.Purchases.Add(po1);
        await db.SaveChangesAsync();
    }
}
