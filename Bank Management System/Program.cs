

using Bank_Management_System.Classes;
using System.Runtime.Intrinsics.X86;

Customer c1 = new Customer();
c1.Name = "Test";
c1.Id = 1;
c1.PhoneNumber = "1234567890";


Console.WriteLine("Account Creating..........");

BankAccount b1 = new BankAccount();

b1.AccountNumber = "1234567890";
b1.Owner = c1;

b1.Deposit(5000);

b1.ShowAccountInfo();

b1.Withdraw(1200);

b1.ShowAccountInfo();

Console.WriteLine("Transaction History:");

foreach (Transaction t in b1.Transactions)
{
    Console.WriteLine($"{t.Id}.{ t.Type} - {t.Amount} - {t.CreatedAt}");
}


b1.ShowAccountInfo();
