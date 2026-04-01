using System;
using System.Collections.Generic;
using System.Text;

namespace Banking_Task
{
    public class Bank
    {
        public const string BankName = "CodeBank";
        public static int TotalAccounts;
        public static readonly DateTime CreatedDate;
        static Bank()
        { CreatedDate = DateTime.Now;
            TotalAccounts = 0;
        }
        public static void ShowBankInfo()
        { Console.WriteLine("\n=== BANK MƏLUMATI ===");
          Console.WriteLine($"Bank Name: {BankName}");
          Console.WriteLine($"Number of Accounts : {TotalAccounts}");
          Console.WriteLine($"Date of creation: {CreatedDate}");
        }
    }
}
