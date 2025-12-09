using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Clothing : Product
    {
        private string size;
        private string colour;
        private string material;

        public string Size { get { return size; } private set { size = value; } }
        public string Colour { get { return colour; } private set { colour = value; } }
        public string Material { get { return material; } private set { material = value; } }

        public Clothing(string productName, float price, float discount, string description,
        string size, string colour, string material) : base(productName, price, discount, description)
        {
            Size = size;
            Colour = colour;
            Material = material;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Size: {size} | Colour: {colour} | Material: {material} |\n");
        }

        public bool IsAvailableInColour(string colourSearch)
        {

            return colourSearch.ToLower() == colour.ToLower();
        }
    }
}
