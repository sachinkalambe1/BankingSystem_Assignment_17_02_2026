// See https://aka.ms/new-console-template for more information
using System;
using System.Reflection.Metadata;
using System.Transactions;

namespace BankSystem
{
    
     abstract   class BankAccount      // Abstraction
    {
       
        private double balance;     // Encapsulation (private field)

       
        public double Balance    // Property (Encapsulation)
        {
            get { return balance; }
            set
            {
                if (value >= 0)
                    balance = value;
            }
        }

        public string AccountHolder { get; set; }

        
        public BankAccount(string name, double amount)   // Constructor
        {
            AccountHolder = name;
            Balance = amount;
        }

        
        public abstract void CalculateInterest();    // Abstract method (Abstraction)

        public void Display()
        {
            Console.WriteLine("Account Holder: " + AccountHolder);
            Console.WriteLine("Balance: " + Balance);
        }
    }

   
    class SavingsAccount : BankAccount            // Inheritance
    {
        public SavingsAccount(string name, double amount)
            : base(name, amount) { }

        
        public override void CalculateInterest()      // Polymorphism (Method Overriding)
        {
            double interest = Balance * 0.05;
            Console.WriteLine("Savings Interest: " + interest);
        }
    }

    class CurrentAccount : BankAccount
    {
        public CurrentAccount(string name, double amount)
            : base(name, amount) { }

       
        public override void CalculateInterest()            // Polymorphism (Method Overriding)
        {
            double interest = Balance * 0.02;
            Console.WriteLine("Current Interest: " + interest);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Account Holder Name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Initial Balance:");
            double amount = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Choose Account Type (1: Savings, 2: Current)");
            int choice = Convert.ToInt32(Console.ReadLine());

            BankAccount account=null;

            if (choice == 1)
                account = new SavingsAccount(name, amount);
            else if (choice == 2)
                account = new CurrentAccount(name, amount);
            else Console.WriteLine("Invalid");

            if (account != null) 
            {
                account.Display();
                account.CalculateInterest();      // Polymorphism
            }
           
            Console.ReadKey();
        }
    }
}
