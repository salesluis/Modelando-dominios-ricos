namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class Subscriptions(DateTime? expiredDate)
{
    private  IList<Payment> _payments = new List<Payment>();
    public DateTime CreateDate { get; private set; } = DateTime.Now;
    public DateTime LastUpdateDate { get; private set; } =  DateTime.Now;
    public DateTime? ExpiredDate { get; private set; } = expiredDate;
    public bool Active { get; private set; } = true;
    public IReadOnlyCollection<Payment> Payments => _payments.ToArray();

    public void AddPayment(Payment payment)
    {
        _payments.Add(payment);
        Touch();

    }
    
    public void Activate()
    {
        Active = true;
        Touch();
    }

    public void Deactivate()
    {
        Active = false;
        Touch();
    }

    private void Touch() => LastUpdateDate = DateTime.Now;
}