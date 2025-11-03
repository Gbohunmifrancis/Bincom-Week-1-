namespace LibraryManagementSystem.Models
{
    // Demonstrates Method Overriding and Liskov Substitution Principle
    public class DVD : LibraryItem
    {
        public string Director { get; set; }
        public int DurationMinutes { get; set; }
        public string Genre { get; set; }

        public DVD(string id, string title, string director, int durationMinutes, string genre)
            : base(id, title)
        {
            Director = director;
            DurationMinutes = durationMinutes;
            Genre = genre;
        }

        // Override abstract method
        public override string GetItemType()
        {
            return "DVD";
        }

        // Override virtual method
        public override string GetDisplayInfo()
        {
            return $"{base.GetDisplayInfo()} - Director: {Director}, Duration: {DurationMinutes} min, Genre: {Genre}";
        }
    }
}
