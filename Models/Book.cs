namespace LibraryManagementSystem.Models
{
    // Demonstrates Method Overriding and Liskov Substitution Principle
    public class Book : LibraryItem
    {
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int Pages { get; set; }

        public Book(string id, string title, string author, string isbn, int pages)
            : base(id, title)
        {
            Author = author;
            ISBN = isbn;
            Pages = pages;
        }

        // Override abstract method
        public override string GetItemType()
        {
            return "Book";
        }

        // Override virtual method
        public override string GetDisplayInfo()
        {
            return $"{base.GetDisplayInfo()} by {Author} - ISBN: {ISBN}, Pages: {Pages}";
        }
    }
}
