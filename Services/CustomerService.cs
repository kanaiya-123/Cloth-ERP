using Microsoft.EntityFrameworkCore;
using ClothERP.Data;
using ClothERP.DTOs;
using ClothERP.Models;

namespace ClothERP.Services;

public class CustomerService(ClothErpDbContext db)
{
    public async Task<PagedResponse<CustomerDto>> GetCustomersAsync(int page, int pageSize, string search, string type, string status)
    {
        var query = db.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(q) || c.Mobile.Contains(q) || c.Email.ToLower().Contains(q) || c.CustomerCode.ToLower().Contains(q));
        }
        if (!string.IsNullOrWhiteSpace(type)) query = query.Where(c => c.CustomerType == type);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(c => c.Status == status);

        var allItems = await query.OrderByDescending(c => c.CreatedOn)
            .Select(c => MapToDto(c)).ToListAsync();
        var total = allItems.Count;
        var items = allItems.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResponse<CustomerDto>(true, items, total, page, pageSize);
    }

    public async Task<ApiResponse<CustomerDto>> GetCustomerAsync(int id)
    {
        var c = await db.Customers.FindAsync(id);
        return c is null ? new ApiResponse<CustomerDto>(false, "Not found.") : new ApiResponse<CustomerDto>(true, "OK", MapToDto(c));
    }

    public async Task<ApiResponse<CustomerDto>> CreateCustomerAsync(CreateCustomerRequest req)
    {
        var count = await db.Customers.CountAsync();
        var customer = new Customer
        {
            CustomerCode = $"CUST-{(count + 1):D4}",
            Name = req.Name.Trim(),
            ContactPerson = req.ContactPerson,
            Mobile = req.Mobile,
            Email = req.Email.Trim().ToLower(),
            Gstin = req.Gstin,
            Pan = req.Pan,
            CustomerType = req.CustomerType,
            PaymentTerms = req.PaymentTerms,
            CreditLimit = req.CreditLimit,
            CreditDays = req.CreditDays,
            DefaultPaymentMethod = req.DefaultPaymentMethod,
            BillingAddressLine1 = req.BillingAddressLine1,
            BillingAddressLine2 = req.BillingAddressLine2,
            BillingCity = req.BillingCity,
            BillingState = req.BillingState,
            BillingPincode = req.BillingPincode,
            Notes = req.Notes,
            CreatedOn = DateTime.UtcNow
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return new ApiResponse<CustomerDto>(true, "Customer created.", MapToDto(customer));
    }

    public async Task<ApiResponse<CustomerDto>> UpdateCustomerAsync(int id, CreateCustomerRequest req)
    {
        var c = await db.Customers.FindAsync(id);
        if (c is null) return new ApiResponse<CustomerDto>(false, "Not found.");
        c.Name = req.Name; c.ContactPerson = req.ContactPerson; c.Mobile = req.Mobile;
        c.Email = req.Email; c.Gstin = req.Gstin; c.Pan = req.Pan;
        c.CustomerType = req.CustomerType; c.PaymentTerms = req.PaymentTerms;
        c.CreditLimit = req.CreditLimit; c.CreditDays = req.CreditDays;
        c.DefaultPaymentMethod = req.DefaultPaymentMethod;
        c.BillingAddressLine1 = req.BillingAddressLine1; c.BillingAddressLine2 = req.BillingAddressLine2;
        c.BillingCity = req.BillingCity; c.BillingState = req.BillingState; c.BillingPincode = req.BillingPincode;
        c.Notes = req.Notes; c.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new ApiResponse<CustomerDto>(true, "Customer updated.", MapToDto(c));
    }

    public async Task<ApiResponse<object>> DeleteCustomerAsync(int id)
    {
        var c = await db.Customers.FindAsync(id);
        if (c is null) return new ApiResponse<object>(false, "Not found.");
        db.Customers.Remove(c);
        await db.SaveChangesAsync();
        return new ApiResponse<object>(true, "Customer deleted.");
    }

    private static CustomerDto MapToDto(Customer c) => new()
    {
        Id = c.Id, CustomerCode = c.CustomerCode, Name = c.Name, ContactPerson = c.ContactPerson,
        Mobile = c.Mobile, Email = c.Email, Gstin = c.Gstin, Pan = c.Pan,
        CustomerType = c.CustomerType, Status = c.Status, PaymentTerms = c.PaymentTerms,
        CreditLimit = c.CreditLimit, CreditDays = c.CreditDays,
        DefaultPaymentMethod = c.DefaultPaymentMethod,
        BillingCity = c.BillingCity, BillingState = c.BillingState,
        Notes = c.Notes, CreatedOn = c.CreatedOn.ToString("yyyy-MM-dd")
    };
}

