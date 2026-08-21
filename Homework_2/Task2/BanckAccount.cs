using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    class BanckAccount
    {
        private int balance;


        public void Withdraw(double amount)
        {
            if(amount <= balance)
            {
                balance -= (int)amount;
            }
            else
            {
                Console.WriteLine("not balance");
            }
        }
       public void Deposit(double amount)
        {
            balance += (int)amount;
        }
    

        public void ShowBalance()
        {
            Console.WriteLine($"balance : {balance}");
        }
      

    }
}
