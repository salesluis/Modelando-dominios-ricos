namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class CreditPayment : Payment
{
    public string CardHolderName { get; private set; }
    public string CardNumber { get; private set; }
    public string LastTransectionNumber { get; private set; }
}