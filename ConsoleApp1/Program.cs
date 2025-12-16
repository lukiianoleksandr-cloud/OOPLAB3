using System;

class Program
{
    static void Main(string[] args)
    {
        Person person1 = new Person();
        Person person2 = new Person(25);
        Person person3 = new Person("Stamat", 43);

        Console.WriteLine($"{person1.Name} {person1.Age}");
        Console.WriteLine($"{person2.Name} {person2.Age}");
        Console.WriteLine($"{person3.Name} {person3.Age}");
    }
}