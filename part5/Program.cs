namespace part5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1.View Account Details");
            Console.WriteLine("2.Deposite Money");
            Console.WriteLine("3.Withdraw Money");
            Console.WriteLine("4.Exit");
            Console.WriteLine("Enter Your choice(1-4):");
            int choice=Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                Console.WriteLine("You selected:View Account Details");
            }
            else if(choice == 2)
            {
                Console.WriteLine("You selected:Deposite Money"); 
            }
            else if(choice == 3)
            {
                Console.WriteLine("You selected:Withdraw Money");
            }
            else if (choice == 4)
            {
                Console.WriteLine("Thank you! Exiting.....");
            }
            else 
            {
                Console.WriteLine("Invaild Choice ! Try Again.");
            }
        }
    }
}
