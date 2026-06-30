using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public class BankTransferPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine("Processing Bank Transfer Payment");
        }
    }
}
