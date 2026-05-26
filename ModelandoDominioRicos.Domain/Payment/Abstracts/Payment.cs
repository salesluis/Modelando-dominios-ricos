namespace ModelandoDominioRicos.Domain.Payment.Abstracts;

public abstract class Payment(
    DateTime paidDate,
    DateTime expiredDate,
    decimal total,
    decimal totalPaid,
    string payed,
    string document,
    string email,
    string address)
{
    public string Number { get; private set; } = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 8).ToUpper();
    public DateTime PaidDate { get; private set; } = paidDate;
    public DateTime ExpiredDate { get; private set; } = expiredDate;
    public decimal Total { get; private set; } = total;
    public decimal TotalPaid { get; private set; } = totalPaid;
    public string Payed { get; private set; } = payed;
    public string Document { get; private set; } = document;
    public string Email  { get; private set; } = email;
    public string Address { get; private set; } = address;
}