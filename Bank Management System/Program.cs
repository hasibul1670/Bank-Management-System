using Bank_Management_System.Classes;
using System.Collections.Concurrent;

Customer c1 = new Customer
{
Name = "Test",
Id = 1,
PhoneNumber = "0172376222"
};


Customer c2 = new Customer
{
    Name = "Test2",
    Id = 2,
    PhoneNumber = "0183636732"
};

BankAccount b1 = new BankAccount("ACC-00001", c1);
BankAccount b2 = new BankAccount("ACC-00002", c2);

BankService bs = new BankService();
bs.AddAccount(b1);
bs.AddAccount(b2);


//bs.ShowAllAccounts();//eee

BankAccount? found = bs.GetAccountByNumber("ACC-00003");
found?.ShowAccountInfo();


Console.WriteLine("Transaction History........");

//foreach (Transaction t in b1.Transactions)
//{
//    Console.WriteLine($"{t.Id}.{ t.Type} - {t.Amount} - {t.CreatedAt}");
//}

//b1.ShowAccountInfo();
