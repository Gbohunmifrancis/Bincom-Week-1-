using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Factories;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     LIBRARY MANAGEMENT SYSTEM - SOLID & DESIGN PATTERNS       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

            // ═══════════════════════════════════════════════════════════════
            // SINGLETON PATTERN - Logger instance
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("1️⃣  SINGLETON PATTERN - Logger");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            var logger = Logger.Instance;
            logger.Log("Application started - demonstrating Singleton pattern");
            Console.WriteLine("✓ Only ONE instance of Logger exists throughout the application\n");

            // ═══════════════════════════════════════════════════════════════
            // DEPENDENCY INJECTION - Setup
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("2️⃣  DEPENDENCY INJECTION - Service Setup");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            
            // Create repositories (Data Access Layer)
            IRepository<LibraryItem> itemRepository = new LibraryItemRepository();
            IRepository<Member> memberRepository = new MemberRepository();
            
            // Create notification service (Interface Segregation Principle)
            INotifiable notificationService = new EmailNotificationService();
            
            // Inject dependencies into services (Dependency Inversion Principle)
            ILibraryService libraryService = new LibraryService(
                itemRepository,
                notificationService,
                logger
            );
            
            IMemberService memberService = new MemberService(
                memberRepository,
                notificationService,
                logger
            );
            
            Console.WriteLine("✓ Services created with dependency injection");
            Console.WriteLine("✓ All dependencies are interfaces (abstractions), not concrete classes\n");

            // ═══════════════════════════════════════════════════════════════
            // FACTORY PATTERN - Creating Library Items
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("3️⃣  FACTORY PATTERN - Creating Library Items");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            
            ILibraryItemFactory itemFactory = new LibraryItemFactory();
            
            // Using factory to create different types of items
            var book1 = itemFactory.CreateItem("book", "B001", "Clean Code", "Robert C. Martin", "978-0132350884", 464);
            var book2 = itemFactory.CreateItem("book", "B002", "Design Patterns", "Gang of Four", "978-0201633610", 395);
            var magazine1 = itemFactory.CreateItem("magazine", "M001", "National Geographic", "Nat Geo Society", 150, DateTime.Now.AddMonths(-1));
            var dvd1 = itemFactory.CreateItem("dvd", "D001", "The Matrix", "Wachowski Brothers", 136, "Sci-Fi");
            
            Console.WriteLine("✓ Factory pattern encapsulates object creation logic\n");

            // ═══════════════════════════════════════════════════════════════
            // REPOSITORY PATTERN - Adding Items
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("4️⃣  REPOSITORY PATTERN - Data Access");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            
            libraryService.AddItem(book1);
            libraryService.AddItem(book2);
            libraryService.AddItem(magazine1);
            libraryService.AddItem(dvd1);
            
            Console.WriteLine("✓ Repository pattern separates data access from business logic\n");

            // ═══════════════════════════════════════════════════════════════
            // LISKOV SUBSTITUTION PRINCIPLE - Polymorphism
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("5️⃣  LISKOV SUBSTITUTION PRINCIPLE - Polymorphism");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            Console.WriteLine("All items can be treated as LibraryItem (base class):\n");
            
            foreach (var item in libraryService.GetAllItems())
            {
                // Polymorphism - calling overridden methods
                Console.WriteLine(item.GetDisplayInfo());
            }
            
            Console.WriteLine("\n✓ Derived classes (Book, Magazine, DVD) can substitute base class");
            Console.WriteLine("✓ Method overriding works correctly\n");

            // ═══════════════════════════════════════════════════════════════
            // SINGLE RESPONSIBILITY PRINCIPLE
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("6️⃣  SINGLE RESPONSIBILITY PRINCIPLE");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            Console.WriteLine("✓ LibraryService: Handles business logic");
            Console.WriteLine("✓ LibraryItemRepository: Handles data access");
            Console.WriteLine("✓ NotificationService: Handles notifications");
            Console.WriteLine("✓ Logger: Handles logging");
            Console.WriteLine("Each class has ONE reason to change!\n");

            // ═══════════════════════════════════════════════════════════════
            // OPEN/CLOSED PRINCIPLE
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("7️⃣  OPEN/CLOSED PRINCIPLE");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            Console.WriteLine("✓ LibraryItem is open for extension (can create new types)");
            Console.WriteLine("✓ LibraryItem is closed for modification (base class unchanged)");
            Console.WriteLine("✓ Factory pattern supports adding new item types without modifying existing code\n");

            // ═══════════════════════════════════════════════════════════════
            // INTERFACE SEGREGATION PRINCIPLE
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("8️⃣  INTERFACE SEGREGATION PRINCIPLE");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            Console.WriteLine("✓ IEmailService - Only email methods");
            Console.WriteLine("✓ ISMSService - Only SMS methods");
            Console.WriteLine("✓ INotifiable - Generic notification interface");
            Console.WriteLine("✓ Classes implement only the interfaces they need\n");

            // ═══════════════════════════════════════════════════════════════
            // DEPENDENCY INVERSION PRINCIPLE
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("9️⃣  DEPENDENCY INVERSION PRINCIPLE");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            Console.WriteLine("✓ High-level modules (Services) depend on abstractions (Interfaces)");
            Console.WriteLine("✓ Low-level modules (Repositories) also depend on abstractions");
            Console.WriteLine("✓ Both depend on interfaces, not concrete implementations\n");

            // ═══════════════════════════════════════════════════════════════
            // PRACTICAL DEMONSTRATION - Member Registration and Item Checkout
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("🔟  PRACTICAL DEMONSTRATION");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            
            // Register members
            Console.WriteLine("\n📋 Registering Members:");
            var member1 = new Member("MEM001", "John Doe", "john.doe@email.com", MembershipType.Premium);
            var member2 = new Member("MEM002", "Jane Smith", "jane.smith@email.com", MembershipType.Basic);
            
            memberService.RegisterMember(member1);
            memberService.RegisterMember(member2);

            // Check out items
            Console.WriteLine("\n📚 Checking Out Items:");
            libraryService.CheckOutItem("B001", "john.doe@email.com");
            libraryService.CheckOutItem("D001", "jane.smith@email.com");

            // Try to check out unavailable item
            Console.WriteLine("\n🚫 Attempting to Check Out Already Borrowed Item:");
            try
            {
                libraryService.CheckOutItem("B001", "jane.smith@email.com");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            // Return items
            Console.WriteLine("\n📥 Returning Items:");
            libraryService.ReturnItem("B001");

            // ═══════════════════════════════════════════════════════════════
            // METHOD OVERLOADING DEMONSTRATION
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("\n1️⃣1️⃣  METHOD OVERLOADING - Factory Methods");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
            Console.WriteLine("Factory has multiple CreateBook/CreateMagazine/CreateDVD methods");
            Console.WriteLine("✓ Same method name, different parameters (Method Overloading)\n");

            // ═══════════════════════════════════════════════════════════════
            // DISPLAY ALL LOGS
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("\n1️⃣2️⃣  APPLICATION LOGS (Singleton Logger)");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("All logs from the SINGLE Logger instance:\n");
            foreach (var log in logger.GetLogs().TakeLast(10))
            {
                Console.WriteLine(log);
            }

            // ═══════════════════════════════════════════════════════════════
            // SUMMARY
            // ═══════════════════════════════════════════════════════════════
            Console.WriteLine("\n\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                          SUMMARY                               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine("\n✅ SOLID PRINCIPLES:");
            Console.WriteLine("   • Single Responsibility Principle (SRP)");
            Console.WriteLine("   • Open/Closed Principle (OCP)");
            Console.WriteLine("   • Liskov Substitution Principle (LSP)");
            Console.WriteLine("   • Interface Segregation Principle (ISP)");
            Console.WriteLine("   • Dependency Inversion Principle (DIP)");
            
            Console.WriteLine("\n✅ DESIGN PATTERNS:");
            Console.WriteLine("   • Singleton Pattern (Logger)");
            Console.WriteLine("   • Factory Pattern (LibraryItemFactory)");
            Console.WriteLine("   • Repository Pattern (Data Access Layer)");
            Console.WriteLine("   • Dependency Injection (Constructor Injection)");
            
            Console.WriteLine("\n✅ ADVANCED OOP CONCEPTS:");
            Console.WriteLine("   • Abstract Classes (LibraryItem)");
            Console.WriteLine("   • Interfaces (IRepository, IService, etc.)");
            Console.WriteLine("   • Method Overriding (GetItemType, GetDisplayInfo)");
            Console.WriteLine("   • Method Overloading (Factory methods)");
            Console.WriteLine("   • Encapsulation (Private fields, Public properties)");
            Console.WriteLine("   • Polymorphism (Base class references)");
            Console.WriteLine("   • Inheritance (Book, Magazine, DVD extend LibraryItem)");
            
            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
