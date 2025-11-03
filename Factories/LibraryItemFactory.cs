using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Factories
{
    // FACTORY PATTERN
    // Demonstrates Open/Closed Principle - Open for extension, closed for modification
    // Creates different types of LibraryItem objects without exposing creation logic
    public class LibraryItemFactory : ILibraryItemFactory
    {
        // Method Overloading - multiple methods with same name but different parameters
        public LibraryItem CreateItem(string type, params object[] args)
        {
            return type.ToLower() switch
            {
                "book" => CreateBook(args),
                "magazine" => CreateMagazine(args),
                "dvd" => CreateDVD(args),
                _ => throw new ArgumentException($"Unknown item type: {type}")
            };
        }

        // Overloaded factory methods for specific types
        public Book CreateBook(string id, string title, string author, string isbn, int pages)
        {
            Logger.Instance.Log($"Creating new Book: {title}");
            return new Book(id, title, author, isbn, pages);
        }

        public Magazine CreateMagazine(string id, string title, string publisher, int issueNumber, DateTime publicationDate)
        {
            Logger.Instance.Log($"Creating new Magazine: {title}");
            return new Magazine(id, title, publisher, issueNumber, publicationDate);
        }

        public DVD CreateDVD(string id, string title, string director, int duration, string genre)
        {
            Logger.Instance.Log($"Creating new DVD: {title}");
            return new DVD(id, title, director, duration, genre);
        }

        // Private helper methods
        private Book CreateBook(object[] args)
        {
            if (args.Length < 5)
                throw new ArgumentException("Insufficient arguments for creating a Book");

            return CreateBook(
                args[0].ToString()!,
                args[1].ToString()!,
                args[2].ToString()!,
                args[3].ToString()!,
                Convert.ToInt32(args[4])
            );
        }

        private Magazine CreateMagazine(object[] args)
        {
            if (args.Length < 5)
                throw new ArgumentException("Insufficient arguments for creating a Magazine");

            return CreateMagazine(
                args[0].ToString()!,
                args[1].ToString()!,
                args[2].ToString()!,
                Convert.ToInt32(args[3]),
                Convert.ToDateTime(args[4])
            );
        }

        private DVD CreateDVD(object[] args)
        {
            if (args.Length < 5)
                throw new ArgumentException("Insufficient arguments for creating a DVD");

            return CreateDVD(
                args[0].ToString()!,
                args[1].ToString()!,
                args[2].ToString()!,
                Convert.ToInt32(args[3]),
                args[4].ToString()!
            );
        }
    }
}
