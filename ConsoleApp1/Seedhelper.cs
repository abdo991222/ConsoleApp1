using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp1.Books;

namespace ConsoleApp1
{
    internal class Seedhelper
    {
        public static void Seed(ReadMoreBooksDbContext db)
        {
            var fiction = new Category
            {
                Name = "Fiction",
                Description = "Imaginative narratives and storytelling",
                IsActive = true
            };
            var nonFiction = new Category
            {
                Name = "Non-Fiction",
                Description = "Factual works based on real events and people",
                IsActive = true
            };
            var scienceFiction = new Category
            {
                Name = "Science Fiction",
                Description = "Futuristic concepts, space, and technology",
                IsActive = true
            };
            var vintage = new Category
            {
                Name = "Vintage",
                Description = "Classic titles no longer actively promoted",
                IsActive = false
            };

            db.Categories.AddRange(fiction, nonFiction, scienceFiction, vintage);

            var orwell = new Author
            {
                FirstName = "George",
                LastName = "Orwell",
                Email = "george.orwell@readmore.com",
                Biography = "English novelist best known for Animal Farm and Nineteen Eighty-Four.",
                DateOfBirth = new DateTime(1903, 6, 25)
            };


            db.Authors.AddRange(orwell);

            db.Books.AddRange(
                new Book
                {
                    Title = "Nineteen Eighty-Four",
                    Isbn = "978-0-452-28423-4",
                    Price = 12.99m,
                    Pages = 328,
                    PublishedYear = 1949,
                    IsInStock = true,
                    Author = orwell,
                    Category = fiction
                }
            );

            db.SaveChanges();
        }
    }
}
}
