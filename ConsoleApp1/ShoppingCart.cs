using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class ShoppingCart : IShoppingCart
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public void CheckOut()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Your cart is empty. Add something first!\n");
                return;
            }

            Console.WriteLine("\n=== Items in Your Cart ===");
            foreach (var p in products)
            {
                Console.WriteLine($"- {p.ProductName} (${p.Price:0.00})");
            }

            float total = CalculateTotal();
            Console.WriteLine($"\nTotal amount before payment: ${total:0.00}");

            Console.WriteLine("\nDo you wish to checkout? (Y/N)");
            string input = Console.ReadLine();

            if (input.ToUpper() != "Y")
            {
                Console.WriteLine("Checkout cancelled. You may continue shopping.\n");
                return;
            }

            // ✅ Ask for payment type
            Console.WriteLine("\nSelect payment method:");
            Console.WriteLine("1 - Credit Card");
            Console.WriteLine("2 - PayPal");
            Console.WriteLine("3 - Cash");
            Console.Write("Enter your choice: ");
            string methodChoice = Console.ReadLine();

            PaymentMethod payment = null;

            switch (methodChoice)
            {
                case "1":
                    Console.Write("Enter card number: ");
                    string cardNumber = Console.ReadLine();
                    Console.Write("Enter card holder name: ");
                    string holder = Console.ReadLine();
                    payment = new CreditCard(1, total, 1164);
                    break;

                case "2":
                    Console.Write("Enter PayPal email: ");
                    string email = Console.ReadLine();
                    payment = new PayPal(2, total, email);
                    break;

                case "3":
                    payment = new Cash(3, total);
                    break;

                default:
                    Console.WriteLine("Invalid payment choice. Returning to menu.\n");
                    return;
            }
           
            Console.WriteLine();
            payment.ProcessPayment();

            Console.WriteLine("Payment complete! Thank you for your purchase!\n");

            products.Clear(); // Empty the cart
        }


        public float CalculateTotal()
        {
            float total = 0;
            foreach (var p in products)
            {
                total += p.Price;
            }
            return total;
        }

        public void RemoveProduct(Product product)
        {

            if (products.Remove(product))
            {
                Console.WriteLine($"{product.ProductName} removed from cart.");
            }
            else
            {
                Console.WriteLine($"{product.ProductName} not found in cart.");
            }
        }

        public void DisplayCart()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Your cart is empty.\n");
                return;
            }

            Console.WriteLine("\n--- Your Cart ---");
            foreach (var p in products)
            {
                Console.WriteLine(p.ProductName);
                Console.WriteLine();
            }
        }

        public bool IsEmpty()
        {
            return products.Count == 0;
        }

        public List<Product> GetItems()
        {
            return products;
        }


    }
}
