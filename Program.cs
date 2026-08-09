class Program
{
    // static void Main()
    // {
    //     Student student1 = new Student("Ali", 22);
        
    //     student1.Introduce();

    //     student1.Name = "Ali";
    //     student1.Age = 27;
        
    //     student1.Introduce();
    // }

    // static void Main()
    // {

    //     BankAccount myAccount = new BankAccount(1000m);

    //     myAccount.ShowBalance();

    //     myAccount.Deposit(500m);
    //     myAccount.ShowBalance();

    //     myAccount.Withdraw(200m);
    //     myAccount.ShowBalance();

    //     myAccount.Withdraw(2000m);
    //     myAccount.ShowBalance();

    //     myAccount.Deposit(-100m);
    //     myAccount.ShowBalance();
    // }

    // static void Main()
    // {

    //     Console.Write("Enter first number (normal): ");
    //     int num1 = int.Parse(Console.ReadLine() ?? "0");

    //     Console.Write("Enter second number (ref): ");
    //     int num2 = int.Parse(Console.ReadLine() ?? "0");

    //     Console.Write("Enter third number (out): ");
    //     int num3 = int.Parse(Console.ReadLine() ?? "0");

    //     Console.WriteLine($"normal number: {num1}");
    //     Console.WriteLine($"ref number: {num2}");
    //     Console.WriteLine($"out number: {num3}");

    //     Statistics stats = new Statistics();

    //     stats.AnalyzeNumbers(num1, ref num2, out num3);

    //     Console.WriteLine($"unchanged number result: {num1}");
    //     Console.WriteLine($"squared number result: {num2}");
    //     Console.WriteLine($"sum number result: {num3}");

    // }

    static void Main()
    {
        Console.Write("Enter the size of the array: ");
        string sizeInput = Console.ReadLine() ?? "";
        int size = 0;
        bool sizeValid = false;

        while (!sizeValid)
        {
            if (int.TryParse(sizeInput, out size) && size >= 0)
            {
                sizeValid = true;
            }
            else
            {
                Console.Write("Invalid input! Please enter a valid positive number: ");
                sizeInput = Console.ReadLine() ?? "";
            }
        }

        int[] myArray = new int[size];

        for (int i = 0; i < size; i++)
        {
            bool elementValid = false;

            while (!elementValid)
            {
                Console.Write($"Enter element {i + 1}: ");
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value))
                {
                    myArray[i] = value;
                    elementValid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter a valid integer number.");
                }
            }
        }

        int maxValue = 0;
        double avgValue;

        ArrayAnalyzer analyzer = new ArrayAnalyzer();
        analyzer.AnalyzeArray(myArray, ref maxValue, out avgValue);

        Console.WriteLine($"Maximum number (max): {maxValue}");
        Console.WriteLine($"Average (average): {avgValue:F2}");
    }
}