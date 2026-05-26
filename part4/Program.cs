namespace part4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Thirushanthi";
            string accNo = "123456789";
            decimal balance = 500000m;
            Console.Clear();
            Console.WriteLine("Account Details");
            Console.WriteLine("Name:"+name);
            Console.WriteLine("Account Number:" + accNo);
            Console.WriteLine("Balance:Rs." + balance);
            Console.WriteLine("Balance:Rs."+balance.ToString("F2"));
            
            
        }
    }
}
