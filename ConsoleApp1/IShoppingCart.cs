using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*Define an interface named IShoppingCart with methods for adding products to the cart, removing products, calculating the total price, and checking out.

Implement the IShoppingCart interface in a ShoppingCart class. 
The ShoppingCart class should include methods for managing the shopping cart (add and remove products), 
calculating total price with applying discounts, and completing the purchase by checking out.
*/

namespace ConsoleApp1
{
    public interface IShoppingCart
    {
        public void AddProduct(Product product);
        public void RemoveProduct(Product product);
        public float CalculateTotal();
        public void CheckOut();

        public void DisplayCart();

        public bool IsEmpty();

        public List<Product> GetItems();

    }
}
