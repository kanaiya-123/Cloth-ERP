namespace ClothERP.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string CustomerCode { get; set; } = "";
    public string Name { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Email { get; set; } = "";
    public string Gstin { get; set; } = "";
    public string Pan { get; set; } = "";
    public string CustomerType { get; set; } = "";
    public string Status { get; set; } = "";
    public string PaymentTerms { get; set; } = "";
    public decimal CreditLimit { get; set; }
    public int CreditDays { get; set; }
    public string DefaultPaymentMethod { get; set; } = "";
    public string BillingCity { get; set; } = "";
    public string BillingState { get; set; } = "";
    public string Notes { get; set; } = "";
    public string CreatedOn { get; set; } = "";
}

public class CreateCustomerRequest
{
    public string Name { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string Mobile { get; set; } = "";
    public string Email { get; set; } = "";
    public string Gstin { get; set; } = "";
    public string Pan { get; set; } = "";
    public string CustomerType { get; set; } = "Retail";
    public string PaymentTerms { get; set; } = "";
    public decimal CreditLimit { get; set; }
    public int CreditDays { get; set; }
    public string DefaultPaymentMethod { get; set; } = "Cash";
    public string BillingAddressLine1 { get; set; } = "";
    public string BillingAddressLine2 { get; set; } = "";
    public string BillingCity { get; set; } = "";
    public string BillingState { get; set; } = "";
    public string BillingPincode { get; set; } = "";
    public string Notes { get; set; } = "";
}

