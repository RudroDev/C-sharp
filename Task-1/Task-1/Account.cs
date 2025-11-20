using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    public class Account
    {
        private string accountNo;
        private string accountHolderName;
        private double balance;

        // Default Constructor
        public Account()
        {
            accountNo = "";
            accountHolderName = "";
            balance = 0.0;
        }

        // Parameterized Constructor
        public Account(string accountNo, string accountHolderName, double balance)
        {
            this.accountNo = accountNo;
            this.accountHolderName = accountHolderName;
            this.balance = balance;
        }

        
        public string AccountNo
        {
            get { return accountNo; }
            set { accountNo = value; }
        }

        public string AccountHolderName
        {
            get { return accountHolderName; }
            set { accountHolderName = value; }
        }

        public double Balance
        {
            get { return balance; }
            protected set { balance = value; }   
        }

        // Methods
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine("Account No: " + accountNo);
            Console.WriteLine("Account Holder: " + accountHolderName);
            Console.WriteLine("Balance: " + balance);
        }
    }

}
