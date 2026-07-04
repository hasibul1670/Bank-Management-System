using System;
using System.Collections.Generic;
using System.Text;
using Bank_Management_System.Types;

namespace Bank_Management_System.Classes
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }

        public TransactionType Type { get; set; }

    }
}
