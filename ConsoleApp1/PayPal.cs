using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class PayPal : PaymentMethod
    {
        private string email;
        
        public string Email {  get { return email; } private set { email = value; } }

        public PayPal(int paymentID, float paymentAmount, string email)
        :base(paymentID, paymentAmount)
        {
            Email = email;
        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"User: {email} has been charged {PaymentAmount}\n");
        }
    }
}
