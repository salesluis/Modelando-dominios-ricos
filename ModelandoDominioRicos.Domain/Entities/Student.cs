namespace ModelandoDominioRicos.Domain.Entities;

public class Student(string firstName, string lastName, string document, string email)
{
    private IList<Subscriptions> _subscriptions = new List<Subscriptions>();
    public string FirstName { get; private set; } = firstName;
    public string LastName { get; private set; } = lastName;
    public string Document { get; private set; } = document;
    public string Email { get; private set; } = email;
    public string Address { get; private set; }
    public List<Subscriptions> Subscriptions { get; private set; }
    public IReadOnlyCollection<Subscriptions> Subscriptions 
        => _subscriptions.ToArray();
}