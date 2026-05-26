namespace part_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Thirushanthi";
            string accNo = "123456789";
            decimal balance = 5000000m;
            Console.Clear();
            Console.WriteLine("TSB bank Menu");
            Console.WriteLine("1.View Account Detail");
            Console.WriteLine("2.Deposite Money");
            Console.WriteLine("3.Withdraw Money");
            Console.WriteLine("4.EXIT");
            Console.WriteLine("Enter Your Choice");
            int choice=Convert.ToInt32(Console.ReadLine());
            switch(choice)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("===================================");
                    Console.WriteLine("Account Holder:" + name);
                    Console.WriteLine("Account Number:"+accNo);
                    Console.WriteLine("Balance:Rs." + balance.ToString("F2"));
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("Current Balance:Rs."+ balance.ToString("F2"));
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("Enter Amount to Deposit:Rs.");
                    decimal depositAmount=Convert.ToDecimal(Console.ReadLine());
                    balance += depositAmount;
                    Console.WriteLine("Deposite successfull!");
                    Console.WriteLine("New Balance:Rs." + balance.ToString("F2"));
                      break ;
                case 4:
                    Console.Clear();
                    Console.WriteLine("Enter amount to withdraw:Rs.");
                    decimal withdrawAmount=Convert.ToDecimal(Console.ReadLine());
                    if (withdrawAmount <= balance) 
                    {
                        balance-=withdrawAmount;
                        Console.WriteLine("Withdrawal Successful!");
                        Console.WriteLine("New Balance:Rs."+balance.ToString("F2"));
                    }
                    else 
                    {
                        Console.WriteLine("Insufficient Balance!");
                    }
                    break;
                default:
                    Console.WriteLine("Invalid Chiice! please enter 1-4 only");
                    break;
                
            }
        }
    }
}
