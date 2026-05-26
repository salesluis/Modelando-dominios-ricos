namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class Subscriptions(DateTime? expiredDate)
{
    public DateTime CreateDate { get; private set; }
    public DateTime LastUpdateDate { get; private set; }
    public DateTime? ExpiredDate { get; private set; }
    public bool Active { get; private set; }
    public List<Payment> Payments { get; private set; }
    private  IList<Payment> _payments = new List<Payment>();
    public DateTime CreateDate { get; private set; } = DateTime.Now;
    public DateTime LastUpdateDate { get; private set; } =  DateTime.Now;
    public DateTime? ExpiredDate { get; private set; } = expiredDate;
    public bool Active { get; private set; } = true;
    public IReadOnlyCollection<Payment> Payments => _payments.ToArray();
}