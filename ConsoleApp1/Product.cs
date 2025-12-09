using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Product
    {
        private string productName;
        private float price;
        private float discount;
        private string description;

        public string ProductName { get { return productName; } private set { productName = value; }  }
        public float Price { get { return price; } private set { price = value; } }
        public float Discount { get { return discount; } private set { discount = value; } }
        public string Description { get { return description; } private set { description = value; } }

        public Product(string productName, float price, float discount, string description)
        {
            ProductName = productName;
            Price = price;
            Discount = discount;
            Description = description;
        }

        public float CalculateTax(float taxPercentage)
        {

            if (taxPercentage <= 0 || taxPercentage > 100)
            {
                
                Console.WriteLine("Invalid tax rate. Please enter a number between 0 and 100.\n");
                return 0;
            }

            Console.WriteLine($"\nApplying {taxPercentage}% tax on {ProductName}...");

          
            float discountedPrice = Price - (Price * Discount / 100);


            float taxAmount = discountedPrice * (taxPercentage / 100);


            float priceAfterTax = discountedPrice + taxAmount;


            float roundedTotal = (float)Math.Round(priceAfterTax, 2);

            Console.WriteLine($"Base price: ${Price:0.00}");
            Console.WriteLine($"After {Discount}% discount: ${discountedPrice:0.00}");
            Console.WriteLine($"Tax: ${taxAmount:0.00}");
            Console.WriteLine($"Final price after tax: ${roundedTotal:0.00}\n");
            return roundedTotal;
        }


        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Product Name:  {productName} | Price: ${price} | \n" +
                $"Discount: {discount}% | About: {description} |");
        }

        public void GetPrice()
        {    Console.WriteLine($"Discount of {productName} is {discount}%");

            float roundPrice;

            if (discount > 0)
            {
                float afterDiscount = price - (price * discount / 100);
                roundPrice = (float)Math.Round(afterDiscount, 2);
            }
            else
            {
                roundPrice = price;
                Console.WriteLine($"No discount applied. Price remains: ${roundPrice:0.00}\n");
            }

                

        }

            

    }
}
