using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public class CryptoPayment : PaymentBase
    {
        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine("Processing CryptoPayment");
        }
    }
}
