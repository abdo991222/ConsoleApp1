using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp1.Baseentity;
using static ConsoleApp1.Books;

namespace ConsoleApp1
{
    internal class Consolehelper
    {
        public class Category : BaseEntity
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;

            public bool IsActive { get; set; } = true;

            public ICollection<Book> Books { get; set; } = new List<Book>();
        }

    }
}
