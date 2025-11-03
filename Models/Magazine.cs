namespace LibraryManagementSystem.Models
{
    // Demonstrates Method Overriding and Liskov Substitution Principle
    public class Magazine : LibraryItem
    {
        public string Publisher { get; set; }
        public int IssueNumber { get; set; }
        public DateTime PublicationDate { get; set; }

        public Magazine(string id, string title, string publisher, int issueNumber, DateTime publicationDate)
            : base(id, title)
        {
            Publisher = publisher;
            IssueNumber = issueNumber;
            PublicationDate = publicationDate;
        }

        // Override abstract method
        public override string GetItemType()
        {
            return "Magazine";
        }

        // Override virtual method
        public override string GetDisplayInfo()
        {
            return $"{base.GetDisplayInfo()} - Publisher: {Publisher}, Issue #{IssueNumber}";
        }
    }
}
