using System;
using System.Collections.Generic;
using System.Text;

namespace Interface
{
    public interface IPayment
    {
        void ProcessPayment(decimal amount);
    }
}
