using System;

public class BankAccount
{
    private decimal _balance;

    public BankAccount(decimal initialBalance = 0)
    {
        _balance = initialBalance;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be greater than zero!");
            return;
        }

        if (amount > _balance)
        {
            Console.WriteLine($"Insufficient balance! Current balance: {_balance:C}");
            return;
        }

        _balance -= amount;
        Console.WriteLine($"Amount {amount:C} successfully withdrawn.");
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than zero!");
            return;
        }

        _balance += amount;
        Console.WriteLine($"Amount {amount:C} successfully deposited.");
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Current balance: {_balance:C}");
    }

    public decimal GetBalance()
    {
        return _balance;
    }
}