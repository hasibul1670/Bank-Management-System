using System;
using System.Collections.Generic;
using System.Text;

using Bank_Management_System.Types;


namespace Bank_Management_System.Classes
{
    internal class BankAccount
    {

        public string AccountNumber { get; set; }
        public Customer Owner { get; set; }
        public decimal Balance { get; private set; }

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();

        public void Deposit(decimal amount)
        {
            Balance += amount;
            Transactions.Add(new Transaction
            {
                Id = Transactions.Count + 1,
                Amount = amount,
                Type = TransactionType.Deposit,
                CreatedAt = DateTime.Now,
            });
        }

        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance.");
                return;
            }

            Balance -= amount;
            Transactions.Add(new Transaction
            {
                Id = Transactions.Count + 1,
                Amount = amount,
                Type = TransactionType.Withdraw,
                CreatedAt = DateTime.Now,
            });
        }

        public void ShowAccountInfo()
        {
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Owner Name: {Owner.Name}");
            Console.WriteLine($"Phone: {Owner.PhoneNumber}");
            Console.WriteLine($"Balance: {Balance}");
        }


    }
}
