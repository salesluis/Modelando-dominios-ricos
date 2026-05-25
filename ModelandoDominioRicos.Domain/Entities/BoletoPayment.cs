namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class BoletoPayment : Payment
{
    public string BarCode { get; private set; }
    public string BoletoNumber { get; private set; }
}