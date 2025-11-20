using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
    {
        public record Book
        {
            public string Title { get; init; }
            public string Author { get; init; }
            public double Price { get; init; }

            public Book(string title, string author, double price)
            {
                Title = title;
                Author = author;
                Price = price;
            }

            public void Deconstruct(out string title, out string author, out double price)
            {
                title = Title;
                author = Author;
                price = Price;
            }
        }
    }
