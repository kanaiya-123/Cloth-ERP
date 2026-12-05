using Microsoft.EntityFrameworkCore;
using ClothERP.Models;

namespace ClothERP.Data;

public class ClothErpDbContext : DbContext
{
    public ClothErpDbContext(DbContextOptions<ClothErpDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<PaymentLog> PaymentLogs => Set<PaymentLog>();
    public DbSet<RefundTransaction> RefundTransactions => Set<RefundTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Unique indexes ─────────────────────────────────────────
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(u => u.EmployeeId).IsUnique();

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.CustomerCode).IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Sku).IsUnique();

        modelBuilder.Entity<Sale>()
            .HasIndex(s => s.InvoiceNumber).IsUnique();

        modelBuilder.Entity<Purchase>()
            .HasIndex(p => p.PoNumber).IsUnique();

        // ── Decimal precision ──────────────────────────────────────
        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.CreditLimit).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.MrpPrice).HasPrecision(18, 2);
            e.Property(p => p.SalePrice).HasPrecision(18, 2);
            e.Property(p => p.PurchasePrice).HasPrecision(18, 2);
            e.Property(p => p.GstRate).HasPrecision(5, 2);
        });

        foreach (var saleType in new[] { typeof(Sale) })
        {
            modelBuilder.Entity<Sale>(e =>
            {
                e.Property(s => s.Subtotal).HasPrecision(18, 2);
                e.Property(s => s.Discount).HasPrecision(18, 2);
                e.Property(s => s.TaxableAmount).HasPrecision(18, 2);
                e.Property(s => s.CgstAmount).HasPrecision(18, 2);
                e.Property(s => s.SgstAmount).HasPrecision(18, 2);
                e.Property(s => s.GrandTotal).HasPrecision(18, 2);
                e.Property(s => s.PaidAmount).HasPrecision(18, 2);
            });
        }

        modelBuilder.Entity<SaleItem>(e =>
        {
            e.Property(s => s.Rate).HasPrecision(18, 2);
            e.Property(s => s.Total).HasPrecision(18, 2);
            e.Property(s => s.GstRate).HasPrecision(5, 2);
        });

        modelBuilder.Entity<Purchase>(e =>
        {
            e.Property(p => p.Subtotal).HasPrecision(18, 2);
            e.Property(p => p.Discount).HasPrecision(18, 2);
            e.Property(p => p.TaxAmount).HasPrecision(18, 2);
            e.Property(p => p.GrandTotal).HasPrecision(18, 2);
        });

        modelBuilder.Entity<PurchaseItem>(e =>
        {
            e.Property(p => p.Rate).HasPrecision(18, 2);
            e.Property(p => p.Total).HasPrecision(18, 2);
            e.Property(p => p.GstRate).HasPrecision(5, 2);
        });

        modelBuilder.Entity<PaymentTransaction>(e =>
        {
            e.Property(p => p.Amount).HasPrecision(18, 2);
            e.HasIndex(p => p.OrderId).IsUnique();
            e.HasIndex(p => p.TransactionReference).IsUnique();
            e.HasIndex(p => p.UTR).IsUnique().HasFilter("[UTR] IS NOT NULL AND [UTR] <> ''");
            e.HasIndex(p => new { p.InvoiceId, p.PaymentStatus });
            e.HasOne(p => p.Invoice)
                .WithMany(s => s.Payments)
                .HasForeignKey(p => p.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PaymentLog>(e =>
        {
            e.HasIndex(l => l.ProviderEventId).IsUnique().HasFilter("[ProviderEventId] IS NOT NULL AND [ProviderEventId] <> ''");
            e.HasOne(l => l.PaymentTransaction)
                .WithMany(p => p.Logs)
                .HasForeignKey(l => l.PaymentTransactionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefundTransaction>(e =>
        {
            e.Property(r => r.RefundAmount).HasPrecision(18, 2);
            e.HasIndex(r => r.RefundReference).IsUnique();
            e.HasOne(r => r.PaymentTransaction)
                .WithMany(p => p.Refunds)
                .HasForeignKey(r => r.PaymentTransactionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Seed default admin user ────────────────────────────────
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            EmployeeId = "EMP-2021-001",
            Name = "Suresh Singhania",
            Username = "admin",
            Email = "admin@clotherp.local",
            PasswordHash = "$2a$11$auHSSWPQG6L7ZuhBWe65SepT593lIrnCTr.vIe6FpvK6jv.v.2qbi",
            Phone = "+91 98110 99887",
            Role = "Admin",
            Department = "Executive Administration",
            Branch = "Central Headquarters",
            Status = "Active",
            JoinedDate = new DateTime(2021, 1, 10, 0, 0, 0, DateTimeKind.Utc),
            Bio = "Principal ERP Administrator.",
            CreatedAt = new DateTime(2021, 1, 10, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = "System"
        });
    }
}

