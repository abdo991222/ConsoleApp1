using Microsoft.EntityFrameworkCore;


namespace G_Net_29_EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsoleHelper.PrintHeader("ReadMore Books – Inventory System");

            ConsoleHelper.PrintSection("Step 1 · Connecting to SQL Server");

            var options = new DbContextOptionsBuilder<ReadMoreBooksDbContext>()
                .UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;" +
                    "Database=ReadMoreBooksDb;" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;")
                .Options;

            using var db = new ReadMoreBooksDbContext(options);

            ConsoleHelper.PrintSection("Step 2 · Creating Database");

            bool created = db.Database.EnsureCreated();

            if (created)
                ConsoleHelper.PrintSuccess("Database 'ReadMoreBooksDb' created successfully.");
            else
                ConsoleHelper.PrintSuccess("Database already exists – skipping creation.");

            ConsoleHelper.PrintSection("Step 3 · Verifying Tables");

            var tables = db.Database
                           .SqlQueryRaw<string>(
                               "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES " +
                               "WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME")
                           .ToList();

            foreach (var table in tables)
                ConsoleHelper.PrintSuccess($"Table found → {table}");

            if (created)
            {
                ConsoleHelper.PrintSection("Step 4 · Seeding Sample Data");
                SeedHelper.Seed(db);
                ConsoleHelper.PrintSuccess("Sample categories, authors and books seeded.");
            }

            ConsoleHelper.PrintSection("Step 5 · Current Book Inventory");

            var books = db.Books
                          .Include(b => b.Author)
                          .Include(b => b.Category)
                          .OrderBy(b => b.Title)
                          .ToList();

            Console.WriteLine();
            Console.WriteLine($"  {"TITLE",-42} {"AUTHOR",-20} {"PRICE",7}  {"STOCK",-8}  CATEGORY");
            Console.WriteLine($"  {new string('-', 42)} {new string('-', 20)} {new string('-', 7)}  {new string('-', 8)}  {new string('-', 16)}");

            foreach (var b in books)
            {
                var stock = b.IsInStock ? "In Stock" : "Out";
                Console.ForegroundColor = b.IsInStock ? ConsoleColor.White : ConsoleColor.DarkGray;
                Console.WriteLine(
                    $"  {b.Title,-42} {b.Author.FullName,-20} {b.Price,7:C}  {stock,-8}  {b.Category.Name}");
                Console.ResetColor();
            }

            ConsoleHelper.PrintSection("Step 6 · Inventory Summary");

            ConsoleHelper.PrintInfo($"Total books      : {db.Books.Count()}");
            ConsoleHelper.PrintInfo($"In stock         : {db.Books.Count(b => b.IsInStock)}");
            ConsoleHelper.PrintInfo($"Out of stock     : {db.Books.Count(b => !b.IsInStock)}");
            ConsoleHelper.PrintInfo($"Total authors    : {db.Authors.Count()}");
            ConsoleHelper.PrintInfo($"Active categories: {db.Categories.Count(c => c.IsActive)}");
            ConsoleHelper.PrintInfo($"All categories   : {db.Categories.Count()}");

            ConsoleHelper.PrintHeader("All checks passed – system is ready!");

            ConsoleHelper.PrintSection("EF Core Conventions Applied");
            ConsoleHelper.PrintInfo("• 'Id' suffix          → Primary Key (auto-increment)");
            ConsoleHelper.PrintInfo("• 'AuthorId'           → FK to Authors table");
            ConsoleHelper.PrintInfo("• 'CategoryId'         → FK to Categories table");
            ConsoleHelper.PrintInfo("• ICollection<Book>    → One-to-Many navigation");
            ConsoleHelper.PrintInfo("• string (non-null)    → NOT NULL column");
            ConsoleHelper.PrintInfo("• string? / DateTime?  → NULL column");
            ConsoleHelper.PrintInfo("• DbSet<T> plural name → Table name");

            ConsoleHelper.PrintFooter();
        }
    }
}