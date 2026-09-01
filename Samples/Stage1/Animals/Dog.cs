using System;
namespace Stage1.Animals;

public class Dog : Animal
{
    public Dog(string name) : base(name) 
    {
    }

    public override void MakeSound() 
    {
        Console.WriteLine($"{Name}: Гав!");
    }
}