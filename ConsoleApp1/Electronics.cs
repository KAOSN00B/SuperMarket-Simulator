using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*a.	Electronics Class
Create a derived class named Electronics that will inherit from the Product base class. Include properties Brand, Model, and WarrantyPeriod (in years). 

Methods: 
DisplayInfo – override the base class method to display electronic-specific information including brand, model, and warranty period.
IsWarrantyValid – receives a float for age of the electronic and then returns a bool. The method returns true if the warranty is still valid, and false if it’s past the year.
*/

namespace ConsoleApp1
{
    public class Electronics : Product 
    {
        private string brand;
        private string model;
        private int warrantyPeriod;

        public string Brand { get { return brand; } private set { brand = value; } }
        public int WarrantyPeriod { get { return warrantyPeriod; } private set { warrantyPeriod = value; } }
        public string Model { get { return model; } private set { model = value; } }

        public Electronics(string productName, float price, float discount, string description, 
            string brand, string model, int warrentyPeriod) : base(productName, price, discount, description)
        {
            Brand = brand;
            Model = model;
            warrantyPeriod= warrentyPeriod;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Brand: {brand} | Model: {model} | Warrenty Period: {warrantyPeriod} |\n");

        }

        public bool IsWarrentyValid()
        {

            Console.WriteLine($"How many years ago did you purchase {ProductName}?\n");
            float age = float.Parse(Console.ReadLine());

            if ( age >= 3)
            {
                Console.WriteLine("Warranty has expired for this product\n");
                return false;
            }
            else
            {
                Console.WriteLine("Warranty is still valid for this product\n");
                return true;
            }
        }
    }
}
