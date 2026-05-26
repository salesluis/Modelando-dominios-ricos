namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class CreditPayment(DateTime paidDate, DateTime expiredDate, decimal total, decimal totalPaid, string payed, string document, string email, string address, string cardHolderName, string cardNumber, string lastTransectionNumber) : Payment(paidDate, expiredDate, total, totalPaid, payed, document, email, address)
{
    public string CardHolderName { get; private set; } = cardHolderName;
    public string CardNumber { get; private set; } = cardNumber;
    public string LastTransectionNumber { get; private set; } = lastTransectionNumber;
}