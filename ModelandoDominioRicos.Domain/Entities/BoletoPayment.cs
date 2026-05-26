namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class BoletoPayment(DateTime paidDate, DateTime expiredDate, decimal total, decimal totalPaid, string payed, string document, string email, string address, string barCode, string boletoNumber) : Payment(paidDate, expiredDate, total, totalPaid, payed, document, email, address)
{
    public string BarCode { get; private set; } = barCode;
    public string BoletoNumber { get; private set; } = boletoNumber;
}