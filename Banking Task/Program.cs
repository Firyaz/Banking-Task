using Banking_Task;

class Program
{
    static void Main()
    {
        Bank.ShowBankInfo();
        Account acc1 = new Account("Rasul", 500);
        Account acc2 = new Account("Firyaz", 1000);
        acc1.Deposit(200);
        acc2.Withdraw(1500);
        Bank.ShowBankInfo();
    }
}
