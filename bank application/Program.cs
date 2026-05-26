using System;
using System.Collections.Generic;

namespace BankSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("Enter Bank Name: ");
            string bankName = Console.ReadLine();

            Console.Write("Enter Account Holder Name: ");
            string holder = Console.ReadLine();

            Console.Write("Enter Account Number: ");
            string number = Console.ReadLine();

            decimal balance;

            Console.Write("Enter Initial Balance: ");
            while (!decimal.TryParse(Console.ReadLine(), out balance) || balance < 0)
            {
                Console.Write("Invalid balance. Enter again: ");
            }

            BankAccount account = new BankAccount(holder, number, balance);

            Console.Clear();

            ShowWelcomeMessage(bankName);

            bool running = true;

            while (running)
            {
                ShowMenu();

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                Console.WriteLine();

                switch (choice)
                {
                   
                    case "1":
                        ShowAccountDetails(account, bankName);
                        break;

                    case "2":
                        ShowBalance(account);
                        break;

                    case "3":
                        HandleDeposit(account); 
                        break;

                    case "4":
                        HandleWithdrawal(account); 
                        break;

                    case "5":
                        ShowTransactions(account);
                        break;

                    case "6":
                        Console.WriteLine("Thank you for banking with us!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        static void ShowWelcomeMessage(string bankName)
        {
            Console.WriteLine("======================================");
            Console.WriteLine($"      WELCOME TO {bankName.ToUpper()}");
            Console.WriteLine("======================================");
        }

        static void ShowMenu()
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. View Account Details");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. View Transactions");
            Console.WriteLine("6. Exit");
        }

        static void ShowAccountDetails(BankAccount account, string bankName)
        {
            Console.WriteLine("======================================");
            Console.WriteLine($"Bank Name      : {bankName}");
            Console.WriteLine($"Account Holder : {account.AccountHolder}");
            Console.WriteLine($"Account Number : {account.AccountNumber}");
            Console.WriteLine($"Balance        : {account.Balance:C}");
            Console.WriteLine("======================================");
        }

        static void ShowBalance(BankAccount account)
        {
            Console.WriteLine($"Current Balance: {account.Balance:C}");
        }

        static void HandleDeposit(BankAccount account)
        {
            Console.Write("Enter deposit amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                account.Deposit(amount);
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        static void HandleWithdrawal(BankAccount account)
        {
            Console.Write("Enter withdrawal amount: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
            {
                bool success = account.Withdraw(amount);

                if (!success)
                {
                    Console.WriteLine("Insufficient funds.");
                }
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount.");
            }
        }

       
        static void ShowTransactions(BankAccount account)
        {
            Console.WriteLine("\nTransaction History:");

           
            if (account.Transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
            }
            else
            {
                foreach (string transaction in account.Transactions)
                {
                    Console.WriteLine(transaction);
                }
            }
        }
    }

    class BankAccount
    {
        public string AccountHolder { get; private set; }
        public string AccountNumber { get; private set; }

        public decimal Balance { get; private set; }

        public List<string> Transactions { get; private set; }

        public BankAccount(string holder, string number, decimal initialBalance)
        {
            AccountHolder = holder;
            AccountNumber = number;
            Balance = initialBalance;

            Transactions = new List<string>();
        }

        
        public void Deposit(decimal amount)
        {
            Balance += amount;

            string message =
                $"Deposited {amount:C}. New Balance: {Balance:C}";

            Transactions.Add(message);

            Console.WriteLine(message);
        }

       
        public bool Withdraw(decimal amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;

                string message =
                    $"Withdrawn {amount:C}. New Balance: {Balance:C}";

                Transactions.Add(message);

                Console.WriteLine(message);

                return true;
            }
            else
            {
                string message =
                    $"Failed withdrawal attempt of {amount:C}";

                Transactions.Add(message);

                return false;
            }
        }
    }
}