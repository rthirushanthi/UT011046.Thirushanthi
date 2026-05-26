using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace after_part_7

{
    public class BankAccount
    {
        string accountHolder;
        string accountNumber;
        private decimal balance;
        public BankAccount(string holder, string number, decimal initialBalance)
        {
            accountHolder = holder;
            accountNumber = number;
            balance = initialBalance;
        }
        public class Transaction

        {
            public decimal Amount { get; set; }
            public string Type { get; set; }
            public DateTime Date { get; set; }

        }




        private List<Transaction> transactions = new List<Transaction>();





        public void printDetails()
        {
            Console.WriteLine("Account Holder:" + accountHolder);
            Console.WriteLine(" Account Number:" + accountNumber);
            Console.WriteLine("Balance:" + balance);
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                transactions.Add(new Transaction
                {
                    Amount = amount,
                    Type = "Deposit",
                    Date = DateTime.Now
                });
                Console.WriteLine($"Deposited{amount}.New balance: {balance}");
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }
        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                transactions.Add(new Transaction
                {
                    Amount = amount,
                    Type = "Withdraw",
                    Date = DateTime.Now
                });
                Console.WriteLine($"Withdraw {amount} .New balance:{balance}");
                return true;
            }
            else
            {
                Console.WriteLine("Insufficient funds or invalid amount");
                return false;


            }
        }
            



            public void ShowTransactions()
        {
            if (transactions.Count == 0)

            {
                Console.WriteLine("No Transaction yet.");
                return;
            }
            foreach (var transaction in transactions)
            {
                Console.WriteLine($"{transaction.Date}:{transaction.Type}-${transaction.Amount}");
            }
        }


    }
}
   







