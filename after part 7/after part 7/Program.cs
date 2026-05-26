using System;

namespace after_part_7
{
    class Program
    {
        static void Main(string[] args)
        {
           BankAccount account = new BankAccount("Thirushanthi", "ACC1001", 1000m);
           account.printDetails(); 

            while(true)
            {
                Console.WriteLine("\n --------Menu-------");
                Console.WriteLine("1.Deposit");
                Console.WriteLine("2.Withdraw");
                Console.WriteLine("3.Exit");
                Console.WriteLine("Choose an Option:");

                string choise=Console.ReadLine();

                if (choise == "1")
                {
                    Console.WriteLine("Enter amount to deposit:");
                    decimal amt = decimal.Parse(Console.ReadLine());
                    account.Deposit(amt);
                }
                else if (choise == "2")
                {
                    Console.WriteLine("Enter amount to withdraw:");
                    decimal amt = decimal.Parse(Console.ReadLine());
                    bool success = account.Withdraw(amt);
                    if (!success)
                    {
                        Console.WriteLine("Withdrawal faild.");
                    }
                }
                else if (choise == "3")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choise");
                }
                Console.WriteLine("\n Final Balance");
                account.printDetails();
                account.ShowTransactions();
               
               
            }



        //    string name = "Thirushanthi";
        //    decimal balance = 1000m;

        //    ShowWelcomeMessage();
        //    ShowMenu();
        //    ShowAccountDetails(name, balance);

        //    balance = Deposit(balance);
        //    balance = Withdraw(balance);


        //    Console.WriteLine($"\nFinal Balance: Rs.{balance:F2}");

        //}

        //static void ShowWelcomeMessage()
        //{
        //    Console.WriteLine("Welcome to MY Bank App");
        //    Console.WriteLine("========================");
        //}

        //static void ShowMenu()
        //{
        //    Console.WriteLine("1. Check Balance");
        //    Console.WriteLine("2. Deposit");
        //    Console.WriteLine("3. Withdraw");
        //    Console.WriteLine("4. Exit");
        //}

        //static void ShowAccountDetails(string name, decimal balance)
        //{
        //    Console.WriteLine($"Account Holder: {name}");
        //    Console.WriteLine($"Balance: Rs.{balance:F2}");
        //}

        //static decimal Deposit(decimal balance)
        //{
        //    Console.WriteLine("Enter Amount to Deposit:");

        //    if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        //    {
        //        balance += amount;
        //        Console.WriteLine("Deposit Successful!");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Invalid amount!");
        //    }

        //    return balance;
        //}

        //static decimal Withdraw(decimal balance)
        //{
        //    Console.WriteLine("Enter Amount to Withdraw:");

        //    if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount) && withdrawAmount > 0)
        //    {
        //        if (withdrawAmount <= balance)
        //        {
        //            balance -= withdrawAmount;
        //            Console.WriteLine("Withdrawal Successful!");
        //        }
        //        else
        //        {
        //            Console.WriteLine("Insufficient balance! Transaction failed.");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Invalid amount! Please enter a value greater than 0.");
        //    }

        //    return balance;

        }

        







}
}