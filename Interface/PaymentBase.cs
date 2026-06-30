using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public abstract class PaymentBase
    {
       public abstract void ProcessPayment(decimal amount);

       public void LogTransaction(decimal amount)
        {
            Console.WriteLine($"Transaction logged: {amount}");
        }

    }
}
