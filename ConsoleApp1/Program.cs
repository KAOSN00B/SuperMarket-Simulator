using ConsoleApp1;
List<Product> products = new List<Product>()
{  
    new Book("The Witch of Westport", 18.99f, 2.5f, "Mystery novel", "Clara Vale", "Mystery", 2022),

    new Clothing("Denim Jacket", 59.99f, 10.0f, "Stylish outerwear", "Large", "Blue", "Denim"),
    new Clothing("Graphic Tee", 24.99f, 3.0f, "Casual cotton T-shirt", "Medium", "Black", "Cotton"),

    new Electronics("4K Smart TV", 699.95f, 12.0f, "Ultra HD television", "Samsung", "Q90B", 2),
    new Electronics("Wireless Headphones", 129.99f, 8.0f, "Noise-cancelling headset", "Sony", "WH-1000XM5", 1),
    new Electronics("Laptop", 1499.00f, 15.0f, "High-performance gaming laptop", "Asus", "ROG Zephyrus G15", 3)
};

ShoppingCart cart = new ShoppingCart();

Console.WriteLine("=== Welcome to the Online Shop ===\n");
Console.WriteLine("Available Products:\n");

foreach (var p in products)
{
    p.DisplayInfo();
}

while (true)
{
    

    Console.WriteLine("\nOptions:");
    Console.WriteLine("1 - Add Product to Cart");
    Console.WriteLine("2 - View Cart");
    Console.WriteLine("3 - Checkout");
    Console.WriteLine("4 - Display Available Items");
    Console.WriteLine("5 - Quit Program");

    Console.Write("\nEnter your choice: ");
    string choice = Console.ReadLine();

    // Error handling for empty input
    if (string.IsNullOrWhiteSpace(choice)) // checks if null
    {
        Console.WriteLine("Invalid input! Please try again.\n");
        continue;
    }

    switch (choice.ToUpper())
    {
        case "1":
            Console.Write("Enter Product name: ");
            string input = Console.ReadLine();

            Product found = null;

            foreach (Product item in products)
            {
                if (item.ProductName.Equals(input, StringComparison.OrdinalIgnoreCase))
                {
                    found = item;
                    break;
                }
            }

            if (found != null) // added the check for clothing colour here
            {
                if (found is Clothing cloth)
                {
                    Console.Write("Would you like to check if a colour is available? (yes/no): ");
                    string answer = Console.ReadLine();

                    if (answer.Equals("yes", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.Write("Enter colour to search for: ");
                        string colourSearch = Console.ReadLine();

                        if (cloth.IsAvailableInColour(colourSearch))
                        {
                            Console.WriteLine("Colour is available!\n");
                        }
                        else
                        {
                            Console.WriteLine("Sorry, that colour is not available.\n");
                            break; 
                        }
                    }
                }

                cart.AddProduct(found);
                Console.WriteLine($"{found.ProductName} added to cart.\n");
            }
            else
            {
                Console.WriteLine("Product not found. Please try again.\n");
            }

            break; 


        case "2":
            cart.DisplayCart();
            break;

        case "3":
            float taxPercentage = 12.2f;
            Console.WriteLine("\n=== Checkout ===");

            if (cart.IsEmpty()) // optional helper
            {
                Console.WriteLine("Your cart is empty! Add something first.\n");
                break;
            }

            float grandTotal = 0;

            foreach (Product item in cart.GetItems())
            {
                item.DisplayInfo();
                float totalAfterTax = item.CalculateTax(taxPercentage);
                Console.WriteLine($"Final Price after discounts and tax is {totalAfterTax: 0.00}\n");
                grandTotal += totalAfterTax; 
            }

            Console.WriteLine($"\n Grand Total (after discounts + tax): ${grandTotal:0.00}\n");

            cart.CheckOut();
            break;

        case "4":
            foreach (var p in products)
            {
                p.DisplayInfo();
            }
            break;

        case "5":
            Console.WriteLine("Thank you for visiting our store! Goodbye!");
            Environment.Exit(0);
            break;

        default:
            Console.WriteLine("Invalid choice! Please try again.\n");
            break;
    }
}
   

