using System;
using System.Collections.Generic;
using System.Text;

using Bank_Management_System.Types;


namespace Bank_Management_System.Classes
{
    internal class BankAccount
    {

        public string AccountNumber { get; private set; }
        public Customer Owner { get; private set; }
        public decimal Balance { get; private set; }

        //public List<Transaction> Transactions { get; private set; } = new List<Transaction>();
        private readonly List<Transaction> _t = new List<Transaction>();
        public IReadOnlyList<Transaction> Transactions => _t;

        public BankAccount(string accountNumber, Customer owner)
        {
            AccountNumber = accountNumber;
            Owner = owner;

        }

        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit Amount must be positive");
                return false;
            }
            Balance += amount;
            _t.Add(new Transaction
            {
                Id = Transactions.Count + 1,
                Amount = amount,
                Type = TransactionType.Deposit,
                CreatedAt = DateTime.Now,
            });
            return true;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <=0)
            {
                Console.WriteLine("Withdraw amount must be Positive.");
                return false;
            }
            if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance.");
                return true;
            }

            Balance -= amount;
            _t.Add(new Transaction
            {
                Id = Transactions.Count + 1,
                Amount = amount,
                Type = TransactionType.Withdraw,
                CreatedAt = DateTime.Now,
            });
            return true;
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
