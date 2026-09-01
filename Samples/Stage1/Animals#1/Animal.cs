namespace Stage1.Animals_1;

public abstract class Animal
{
    public string Name { get; } 

    protected Animal(string name)
    {
        Name = name;
    }

    public abstract void MakeSound();
}
