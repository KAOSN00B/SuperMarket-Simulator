using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp1
{
    public abstract class PaymentMethod
    {
        private int paymentID;
        private float paymentAmount;

        public int PaymentID { get { return paymentID; } private set {paymentAmount = value; } }  
        public float PaymentAmount { get { return paymentAmount; } private set { paymentAmount = value; } }

        public PaymentMethod(int paymentID, float paymentAmount)
        {
            PaymentID = paymentID;
            PaymentAmount = paymentAmount;
        }

        public abstract void ProcessPayment();

    }
}
