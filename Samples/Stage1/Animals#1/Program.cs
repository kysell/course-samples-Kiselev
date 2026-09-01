using System; 
using Stage1.Animals_1;
using System;

namespace Stage1
{
    class Program
    {
        static void Main()
        {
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
        }
    }
}


