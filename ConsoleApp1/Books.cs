using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp1.Baseentity;

namespace ConsoleApp1
{
    internal class Books
    {
        public class Book : BaseEntity
        {
            public string Title { get; set; } = string.Empty;
            public string Isbn { get; set; } = string.Empty;   // e.g. "978-3-16-148410-0"
            public decimal Price { get; set; }
            public int Pages { get; set; }
            public int PublishedYear { get; set; }

            public bool IsInStock { get; set; } = true;

            public int AuthorId { get; set; }
            public int CategoryId { get; set; }

            public Author Author { get; set; } = null!;
            public Category Category { get; set; } = null!;
        }

    }
}
