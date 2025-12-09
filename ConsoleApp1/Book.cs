using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Book :  Product
    {
        private string author;
        private string genre;
        private int publicationYear;

        public string Author { get { return author; } private set { author = value; } }
        public string Genre { get { return genre; } private set { genre = value; } }
        public int PublicationYear { get { return publicationYear; } private set { publicationYear = value; } }

        public Book(string productName, float price, float discount, string description,
            string author, string genre, int publicationYear)
        : base(productName, price, discount, description)
        { 
            Author = author;
            Genre = genre;
            PublicationYear = publicationYear;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Author: {author} | Genre: {genre} | Publication Year: {publicationYear} |\n");

        }

        public void IsModern()
        {
            if (publicationYear >= 2015)
            {
                Console.WriteLine($"{ProductName} is a modern book\n");
            }
            else
            {
                Console.WriteLine($"{ProductName} is a classic book\n");
            }
        }
    }
}
