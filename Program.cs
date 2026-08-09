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

    // static void Main()
    // {
    //     Console.Write("Please enter your name: ");
    //     string name = Console.ReadLine();

    //     Console.Write("Please enter your age: ");
    //     string ageInput = Console.ReadLine();

    //     if (int.TryParse(ageInput, out int age))
    //     {
    //         Console.WriteLine($"Hello, {name}. You are {age} years old.");
    //     }
    //     else
    //     {
    //         Console.WriteLine("Invalid age! Please enter a valid number.");
    //     }
    // }

    // static void Main()
    // {
    //     Random random = new Random();
    //     int secretNumber = random.Next(1, 11);
    //     bool isGuessed = false;
    //     int maxAttempts = 5;

    //     int attempt = 1;

    //     while (!isGuessed && attempt <= maxAttempts)
    //     {
    //         Console.Write($"Attempt {attempt}/{maxAttempts} - Enter your guess: ");
    //         string input = Console.ReadLine() ?? "";

    //         if (!int.TryParse(input, out int guess))
    //         {
    //             Console.WriteLine("Please enter a valid number!");
    //             continue;
    //         }

    //         if (guess < 1 || guess > 10)
    //         {
    //             Console.WriteLine("Please enter a number between 1 and 10!");
    //             continue;
    //         }

    //         if (guess == secretNumber)
    //         {
    //             Console.WriteLine($"\nCongratulations! You guessed the number {secretNumber} correctly!");
    //             Console.WriteLine($"You found it in {attempt} attempts!");
    //             isGuessed = true;
    //         }
    //         else
    //         {
    //             Console.WriteLine($"Wrong guess! The number {guess} is incorrect.");

    //             if (guess < secretNumber)
    //                 Console.WriteLine("Hint: The number is higher than your guess.");
    //             else
    //                 Console.WriteLine("Hint: The number is lower than your guess.");

    //             attempt++;

    //             if (attempt > maxAttempts)
    //             {
    //                 Console.WriteLine($"\nYou've used all {maxAttempts} attempts!");
    //                 Console.WriteLine($"The correct number was: {secretNumber}");
    //             }
    //         }
    //     }
    // }

    // static void Main()
    // {
    //     string secretWord = "CSharp";
    //     string guess = "";
    //     int attempts = 0;

    //     Console.WriteLine("=== Guess the Secret Word Game ===");
    //     Console.WriteLine("Try to guess the secret word!");
    //     Console.WriteLine("Hint: It's a programming language.\n");

    //     while (guess != secretWord)
    //     {
    //         Console.Write("Enter your guess: ");
    //         guess = Console.ReadLine() ?? "";
    //         attempts++;

    //         if (guess == secretWord)
    //         {
    //             Console.WriteLine($"\nCongratulations! You guessed the word correctly!");
    //         }
    //         else
    //         {
    //             Console.WriteLine($"Wrong guess! '{guess}' is not the secret word. Please try again.");
    //         }
    //     }
    // }

    static void Main()
    {
        int n = 0;
        bool isValid = false;

        while (!isValid)
        {
            Console.Write("Please enter a positive integer: ");
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out n) && n >= 1)
            {
                isValid = true;
            }
            else
            {
                Console.WriteLine("Invalid input number! Please enter a positive integer grather 0.\n");
            }
        }

        int sum = 0;
        List<int> oddNumbersList = new List<int>();

        for (int i = 1; i <= n; i++)
        {
            if (i % 2 != 0)
            {
                sum += i;
                oddNumbersList.Add(i);
            }
        }

        Console.WriteLine($"\nSum of odd numbers from 1 to {n}: {sum}");
    }

}