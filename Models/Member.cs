namespace LibraryManagementSystem.Models
{
    public class Member
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime MembershipDate { get; set; }
        public MembershipType MembershipType { get; set; }

        public Member(string id, string name, string email, MembershipType membershipType)
        {
            Id = id;
            Name = name;
            Email = email;
            MembershipDate = DateTime.Now;
            MembershipType = membershipType;
        }
    }

    public enum MembershipType
    {
        Basic,
        Premium,
        Student
    }
}
