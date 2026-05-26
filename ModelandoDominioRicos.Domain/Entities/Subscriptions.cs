namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class Subscriptions(DateTime? expiredDate)
{
    public DateTime CreateDate { get; private set; }
    public DateTime LastUpdateDate { get; private set; }
    public DateTime? ExpiredDate { get; private set; }
    public bool Active { get; private set; }
    public List<Payment> Payments { get; private set; }
    public IReadOnlyCollection<Payment> Payments => _payments.ToArray();
}