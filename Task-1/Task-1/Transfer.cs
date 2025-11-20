using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    public class Transfer : Account
    {
        private string receiverAccount;

        // Default Constructor
        public Transfer() : base()
        {
            receiverAccount = "";
        }

        // Parameterized Constructor
        public Transfer(string accountNo, string accountHolder, double balance, string receiverAccount)
            : base(accountNo, accountHolder, balance)
        {
            this.receiverAccount = receiverAccount;
        }

        // Property
        public string ReceiverAccount
        {
            get { return receiverAccount; }
            set { receiverAccount = value; }
        }

        
        public void TransferMoney(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Transferred {amount} to {receiverAccount}");
            }
            else
            {
                Console.WriteLine("Transfer Failed! Insufficient Balance.");
            }
        }

        public void ShowTransferInfo()
        {
            ShowInfo();
            Console.WriteLine("Receiver Account: " + receiverAccount);
        }
    }

}
