using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public class CardPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine("Processing Card Payment");
        }
    }
}
