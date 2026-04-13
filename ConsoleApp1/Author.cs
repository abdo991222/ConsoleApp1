using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;  
using System.Threading.Tasks;       

namespace ConsoleApp1
{
    internal class Author
    {

        public class Author : BaseEntity
        {
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;

            public string? Biography { get; set; }
            public DateTime? DateOfBirth { get; set; }

            public ICollection<Book> Books { get; set; } = new List<Book>();

            public string FullName => $"{FirstName} {LastName}";
        }
    }
}
