using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Transfer t1 = new Transfer("12345", "Rudra Dev", 5000, "98765");

            t1.ShowTransferInfo();

            Console.WriteLine("\nDepositing 2000...");
            t1.Deposit(2000);

            Console.WriteLine("\nWithdrawing 1000...");
            t1.Withdraw(1000);

            Console.WriteLine("\nTrying to transfer 4000...");
            t1.TransferMoney(4000);

            Console.WriteLine("\nFinal Info:");
            t1.ShowTransferInfo();
        }
    }

}
