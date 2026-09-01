namespace BankSystem.Domain.Models;

public class Employee : Person
{
    public string Contract { get; set; }

    public Employee(string name, int age, string contract) 
        : base(name, age)
    {
        Contract = contract;
    }

    
    public void UpdateContractBasedOnData()
    {
        Contract = $"Contract for {Name}, Age: {Age}";
    }
}