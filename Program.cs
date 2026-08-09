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

        static void Main()
    {

        BankAccount myAccount = new BankAccount(1000m);

        myAccount.ShowBalance();

        myAccount.Deposit(500m);
        myAccount.ShowBalance();

        myAccount.Withdraw(200m);
        myAccount.ShowBalance();

        myAccount.Withdraw(2000m);
        myAccount.ShowBalance();

        myAccount.Deposit(-100m);
        myAccount.ShowBalance();
    }
}