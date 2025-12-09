using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp1
{
    public class CreditCard : PaymentMethod
    {
        private int cardNumber;

        public int CardNumber { get {return cardNumber; } private set { value = cardNumber; } }

        public CreditCard(int paymentID, float paymentAmount, int cardNumber)
            :base(paymentID, paymentAmount)
        {
            CardNumber = cardNumber;

        }

        public override void ProcessPayment()
        {
            Console.WriteLine($"Charging {CardNumber} total of {PaymentAmount}\n"); 
        }
        
    }
}
