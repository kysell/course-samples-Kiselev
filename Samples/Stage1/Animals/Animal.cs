namespace Stage1.Animals;

public abstract class Animal
{
    public string Name { get; } 

    protected Animal(string name)
    {
        Name = name;
    }

    public abstract void MakeSound();
}
