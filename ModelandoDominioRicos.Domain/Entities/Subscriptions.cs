namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class Subscriptions
{
    public DateTime CreateDate { get; private set; }
    public DateTime LastUpdateDate { get; private set; }
    public DateTime? ExpiredDate { get; private set; }
    public bool Active { get; private set; }
    public List<Payment> Payments { get; private set; }
}