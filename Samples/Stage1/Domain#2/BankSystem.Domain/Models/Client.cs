namespace BankSystem.Domain.Models;

public class Client : Person
{
    public Client(string name, int age) 
        : base(name, age)
    {
    }
}