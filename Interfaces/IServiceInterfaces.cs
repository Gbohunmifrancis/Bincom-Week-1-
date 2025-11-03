using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    // Demonstrates Dependency Inversion Principle
    // High-level modules depend on abstractions, not concrete implementations

    public interface ILibraryService
    {
        void CheckOutItem(string itemId, string memberId);
        void ReturnItem(string itemId);
        LibraryItem? GetItemById(string itemId);
        IEnumerable<LibraryItem> GetAllItems();
        void AddItem(LibraryItem item);
    }

    public interface IMemberService
    {
        void RegisterMember(Member member);
        Member? GetMemberById(string memberId);
        IEnumerable<Member> GetAllMembers();
    }

    // Factory interface for creating library items
    public interface ILibraryItemFactory
    {
        LibraryItem CreateItem(string type, params object[] args);
    }
}
