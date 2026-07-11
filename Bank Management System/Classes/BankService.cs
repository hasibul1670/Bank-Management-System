using System;
using System.Collections.Generic;
using System.Text;

namespace Bank_Management_System.Classes
{
    internal class BankService
    {
      private readonly List<BankAccount> accounts = new List<BankAccount>();


        public void AddAccount(BankAccount account)
        {
            accounts.Add(account);
        }

        public void RemoveAccount(BankAccount account)
        {
            accounts.Remove(account);
        }
        public BankAccount? GetAccountByNumber(string accountNumber)
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts found.");
                return null;
            }
            if(string.IsNullOrEmpty(accountNumber))
            {
                Console.WriteLine("Account number can not empty");
                return null;

            }
            BankAccount? account = accounts.Find(a => a.AccountNumber == accountNumber);
            if (account == null) {
                Console.WriteLine("Account Not Found");
            }
            return account;
        }

        public void ShowAllAccounts()
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts found.");
                return;
            }
            foreach (BankAccount account in accounts)
            {
                Console.WriteLine($"Account Number: {account.AccountNumber} - Owner: {account.Owner.Name} - Balance: {account.Balance}");
            }
        }
    }
}
