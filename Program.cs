using System;

class Program
{
    // static void Main()
    // {
    //     int age = 25;

    //     const string WelcomeMessage = "C#";

    //     Console.WriteLine($"Welcome Message: {WelcomeMessage}");
    //     Console.WriteLine($"Age: {age}");
    // }

    static void Main()
    {
        Console.Write("Please enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Please enter your age: ");
        string ageInput = Console.ReadLine();

        if (int.TryParse(ageInput, out int age))
        {
            Console.WriteLine($"Hello, {name}. You are {age} years old.");
        }
        else
        {
            Console.WriteLine("Invalid age! Please enter a valid number.");
        }
    }
}