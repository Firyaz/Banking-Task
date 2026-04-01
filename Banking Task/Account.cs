using Banking_Task;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banking_Task
{
    public class Account
    {
        private string _ownerName;
        private double _balance;
        private readonly string _accountNumber;
        private static int _accountCounter = 1000;
        public double Balance
        {
            get { return _balance; }
            private set { if (value >= 0) _balance = value; }
        }
    
public Account(string ownerName, double initialBalance)
        {
            _ownerName = ownerName;
            Balance = initialBalance;
            _accountCounter++;
            _accountNumber = "ACC" + _accountCounter;
            Bank.TotalAccounts++; }
        public void Deposit(double amount)
        { if (amount > 0) Balance += amount; }
        public void Withdraw(double amount)
        { if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Yetersiz vəsait!");
            }
        } } }