namespace ModelandoDominioRicos.Domain.Entities;
using Payment.Abstracts;

public class PayPalPayment(
    DateTime paidDate, 
    DateTime expiredDate, 
    decimal total, 
    decimal totalPaid, 
    string payed,
    string document, 
    string email,
    string address) : Payment(
        paidDate, 
        expiredDate,
        total, 
        totalPaid,
        payed,
        document,
        email,
        address);