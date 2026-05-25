namespace ModelandoDominioRicos.Domain.Payment.Abstracts;

public abstract class Payment
{
    public string Number { get; private set; } = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 8).ToUpper();
    public DateTime PaidDate { get; private set; } 
    public DateTime ExpiredDate { get; private set; } 
    public decimal Total { get; private set; } 
    public decimal TotalPaid { get; private set; } 
    public string Payed { get; private set; } 
    public string Document { get; private set; } 
    public string Email  { get; private set; }
    public string Address { get; private set; }
}