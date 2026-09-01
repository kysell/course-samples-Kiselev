using System;
namespace Stage1.Animals_1;

public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override void MakeSound() 
    { 
        Console.WriteLine($"{Name}: Мяу!");
    }
}