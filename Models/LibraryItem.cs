namespace LibraryManagementSystem.Models
{
    // Base abstract class demonstrating abstraction
    public abstract class LibraryItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public bool IsAvailable { get; set; }

        protected LibraryItem(string id, string title)
        {
            Id = id;
            Title = title;
            IsAvailable = true;
        }

        // Abstract method - must be implemented by derived classes
        public abstract string GetItemType();

        // Virtual method - can be overridden
        public virtual string GetDisplayInfo()
        {
            return $"{GetItemType()}: {Title} (ID: {Id})";
        }

        // Concrete method
        public void CheckOut()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"{Title} has been checked out.");
            }
            else
            {
                Console.WriteLine($"{Title} is not available.");
            }
        }

        public void Return()
        {
            IsAvailable = true;
            Console.WriteLine($"{Title} has been returned.");
        }
    }
}
