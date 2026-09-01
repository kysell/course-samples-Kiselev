using Stage1.Animals;

Animal[] animals = new Animal[]
{
    new Dog("Барбос"),
    new Cat("Мурка"),
    new Dog("Рекс"),
    new Cat("Том")
};


foreach (var animal in animals)
{
    animal.MakeSound();
}