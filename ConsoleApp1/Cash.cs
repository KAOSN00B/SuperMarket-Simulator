using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Cash : PaymentMethod
    {
        public Cash(int paymentID, float paymentAmount) : base(paymentID, paymentAmount)
        {

        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Amount {PaymentAmount} paid in cash\n");
        }
    }
}
