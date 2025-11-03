# Library Management System - SOLID Principles & Design Patterns

## 📚 Project Overview

This C# project demonstrates **SOLID principles**, **design patterns**, and **advanced OOP concepts** through a practical Library Management System implementation.

## 🎯 Learning Objectives

This project teaches:
- ✅ All 5 SOLID Principles
- ✅ Common Design Patterns (Singleton, Factory, Repository, Dependency Injection)
- ✅ Abstract Classes vs Interfaces
- ✅ Method Overloading and Overriding
- ✅ Advanced Encapsulation
- ✅ Polymorphism and Inheritance

---

## 🏗️ Project Structure

```
LibraryManagementSystem/
├── Models/
│   ├── LibraryItem.cs          # Abstract base class
│   ├── Book.cs                 # Concrete implementation
│   ├── Magazine.cs             # Concrete implementation
│   ├── DVD.cs                  # Concrete implementation
│   └── Member.cs               # Member entity
├── Interfaces/
│   ├── IRepositoryInterfaces.cs # Repository & capability interfaces
│   └── IServiceInterfaces.cs    # Service interfaces
├── Repositories/
│   ├── LibraryItemRepository.cs # Data access for items
│   └── MemberRepository.cs      # Data access for members
├── Services/
│   ├── Logger.cs               # Singleton pattern
│   ├── LibraryService.cs       # Business logic
│   ├── MemberService.cs        # Member management
│   └── NotificationServices.cs # Email/SMS services
├── Factories/
│   └── LibraryItemFactory.cs   # Factory pattern
├── Program.cs                  # Main application
└── README.md
```

---

## 🔥 SOLID Principles Explained

### 1. **Single Responsibility Principle (SRP)**
> *A class should have only ONE reason to change*

**Examples in this project:**
- `LibraryService` - Only handles library business logic
- `LibraryItemRepository` - Only handles data access
- `EmailNotificationService` - Only handles email notifications
- `Logger` - Only handles logging

```csharp
// ❌ BAD: Multiple responsibilities
public class LibraryManager
{
    public void AddBook() { /* database logic */ }
    public void SendEmail() { /* email logic */ }
    public void LogActivity() { /* logging logic */ }
}

// ✅ GOOD: Single responsibility
public class LibraryService
{
    private readonly IRepository<LibraryItem> _repository;
    private readonly INotifiable _notificationService;
    private readonly ILoggable _logger;
    
    public void AddItem(LibraryItem item)
    {
        _repository.Add(item);
        _logger.Log($"Added: {item.Title}");
    }
}
```

---

### 2. **Open/Closed Principle (OCP)**
> *Software entities should be OPEN for extension but CLOSED for modification*

**Examples in this project:**
- `LibraryItem` abstract class - Can add new item types (Book, Magazine, DVD) without modifying base class
- `LibraryItemFactory` - Can add new creation methods without changing existing code

```csharp
// Base class - CLOSED for modification
public abstract class LibraryItem
{
    public abstract string GetItemType();
}

// OPEN for extension - Add new types without changing base
public class Book : LibraryItem
{
    public override string GetItemType() => "Book";
}

public class Magazine : LibraryItem
{
    public override string GetItemType() => "Magazine";
}

// Can add more types without modifying LibraryItem!
public class AudioBook : LibraryItem
{
    public override string GetItemType() => "AudioBook";
}
```

---

### 3. **Liskov Substitution Principle (LSP)**
> *Objects of a superclass should be replaceable with objects of its subclasses*

**Examples in this project:**
- Any `Book`, `Magazine`, or `DVD` can be used wherever `LibraryItem` is expected
- All derived classes properly override base methods

```csharp
// Can treat all items as LibraryItem
IEnumerable<LibraryItem> items = libraryService.GetAllItems();

foreach (LibraryItem item in items)
{
    // Works for Book, Magazine, DVD - LSP in action!
    Console.WriteLine(item.GetDisplayInfo());
    item.CheckOut();
}
```

---

### 4. **Interface Segregation Principle (ISP)**
> *Clients should not be forced to depend on interfaces they don't use*

**Examples in this project:**
- Separate `IEmailService` and `ISMSService` instead of one large interface
- Classes implement only what they need

```csharp
// ❌ BAD: Fat interface
public interface INotificationService
{
    void SendEmail(string to, string subject, string body);
    void SendSMS(string phone, string message);
    void SendPushNotification(string userId, string message);
    void SendPostalMail(string address, string content);
}

// ✅ GOOD: Segregated interfaces
public interface IEmailService
{
    void SendEmail(string to, string subject, string body);
}

public interface ISMSService
{
    void SendSMS(string phone, string message);
}

// Classes implement only what they need
public class EmailNotificationService : IEmailService
{
    public void SendEmail(string to, string subject, string body)
    {
        // Only email logic
    }
}
```

---

### 5. **Dependency Inversion Principle (DIP)**
> *Depend on abstractions, not concretions*

**Examples in this project:**
- Services depend on interfaces (`IRepository`, `INotifiable`) not concrete classes
- Dependencies injected via constructor

```csharp
// ❌ BAD: Depends on concrete class
public class LibraryService
{
    private readonly LibraryItemRepository _repository;
    
    public LibraryService()
    {
        _repository = new LibraryItemRepository(); // Tight coupling!
    }
}

// ✅ GOOD: Depends on abstraction
public class LibraryService : ILibraryService
{
    private readonly IRepository<LibraryItem> _repository;
    private readonly INotifiable _notificationService;
    
    // Dependencies injected - Loose coupling!
    public LibraryService(
        IRepository<LibraryItem> repository,
        INotifiable notificationService)
    {
        _repository = repository;
        _notificationService = notificationService;
    }
}
```

---

## 🎨 Design Patterns Implemented

### 1. **Singleton Pattern**
Ensures only ONE instance exists throughout the application.

**File:** `Services/Logger.cs`

```csharp
public sealed class Logger
{
    private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());
    
    private Logger() { } // Private constructor
    
    public static Logger Instance => _instance.Value;
    
    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now}] {message}");
    }
}

// Usage
Logger.Instance.Log("Application started");
Logger.Instance.Log("Item checked out");
```

**Why Singleton?**
- Global point of access
- Single instance ensures consistent logging
- Thread-safe implementation using `Lazy<T>`

---

### 2. **Factory Pattern**
Creates objects without exposing creation logic to the client.

**File:** `Factories/LibraryItemFactory.cs`

```csharp
public class LibraryItemFactory : ILibraryItemFactory
{
    public LibraryItem CreateItem(string type, params object[] args)
    {
        return type.ToLower() switch
        {
            "book" => CreateBook(args),
            "magazine" => CreateMagazine(args),
            "dvd" => CreateDVD(args),
            _ => throw new ArgumentException($"Unknown type: {type}")
        };
    }
}

// Usage
var factory = new LibraryItemFactory();
var book = factory.CreateItem("book", "B001", "Clean Code", "Robert Martin", "978-0132350884", 464);
var dvd = factory.CreateItem("dvd", "D001", "The Matrix", "Wachowski", 136, "Sci-Fi");
```

**Why Factory?**
- Centralizes object creation
- Easy to add new types
- Follows Open/Closed Principle

---

### 3. **Repository Pattern**
Abstracts data access logic from business logic.

**Files:** `Repositories/LibraryItemRepository.cs`, `Repositories/MemberRepository.cs`

```csharp
public interface IRepository<T> where T : class
{
    T? GetById(string id);
    IEnumerable<T> GetAll();
    void Add(T entity);
    void Update(T entity);
    void Delete(string id);
}

public class LibraryItemRepository : IRepository<LibraryItem>
{
    private readonly List<LibraryItem> _items = new();
    
    public void Add(LibraryItem item)
    {
        _items.Add(item);
    }
    
    public LibraryItem? GetById(string id)
    {
        return _items.FirstOrDefault(i => i.Id == id);
    }
}
```

**Why Repository?**
- Separates data access from business logic
- Easy to swap data sources (in-memory, database, API)
- Testable - can mock repositories

---

### 4. **Dependency Injection Pattern**
Injects dependencies through constructor, promoting loose coupling.

**File:** `Services/LibraryService.cs`

```csharp
public class LibraryService : ILibraryService
{
    private readonly IRepository<LibraryItem> _repository;
    private readonly INotifiable _notificationService;
    private readonly ILoggable _logger;
    
    // Constructor Injection
    public LibraryService(
        IRepository<LibraryItem> repository,
        INotifiable notificationService,
        ILoggable logger)
    {
        _repository = repository;
        _notificationService = notificationService;
        _logger = logger;
    }
}

// Usage in Program.cs
var repository = new LibraryItemRepository();
var notificationService = new EmailNotificationService();
var logger = Logger.Instance;

var libraryService = new LibraryService(repository, notificationService, logger);
```

**Why Dependency Injection?**
- Loose coupling - easy to change implementations
- Testable - can inject mock dependencies
- Follows Dependency Inversion Principle

---

## 🔧 Advanced OOP Concepts

### Abstract Classes vs Interfaces

**Abstract Class (`LibraryItem`)**
```csharp
public abstract class LibraryItem
{
    // Can have fields
    public string Id { get; set; }
    
    // Can have concrete methods
    public void CheckOut()
    {
        IsAvailable = false;
    }
    
    // Can have abstract methods
    public abstract string GetItemType();
    
    // Can have virtual methods
    public virtual string GetDisplayInfo()
    {
        return $"{GetItemType()}: {Title}";
    }
}
```

**When to use Abstract Classes:**
- When you have common implementation to share
- When you need fields
- When you want to provide default behavior

**Interface (`IRepository<T>`)**
```csharp
public interface IRepository<T> where T : class
{
    T? GetById(string id);
    IEnumerable<T> GetAll();
    void Add(T entity);
}
```

**When to use Interfaces:**
- When you only need to define contracts
- When you need multiple inheritance
- When unrelated classes should have common behavior

---

### Method Overloading

**Same method name, different parameters**

```csharp
public class LibraryItemFactory
{
    // Overload 1: Generic creation
    public LibraryItem CreateItem(string type, params object[] args) { }
    
    // Overload 2: Specific book creation
    public Book CreateBook(string id, string title, string author, string isbn, int pages) { }
    
    // Overload 3: Simpler book creation
    public Book CreateBook(string id, string title, string author) { }
}
```

---

### Method Overriding

**Derived class provides specific implementation**

```csharp
// Base class
public abstract class LibraryItem
{
    public virtual string GetDisplayInfo()
    {
        return $"{GetItemType()}: {Title}";
    }
}

// Derived class overrides
public class Book : LibraryItem
{
    public override string GetDisplayInfo()
    {
        return $"{base.GetDisplayInfo()} by {Author}";
    }
}
```

---

## 🚀 Running the Project

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022, VS Code, or Rider

### Steps

1. **Clone or navigate to the project directory**
   ```bash
   cd "C:\Users\FRANCIS GBOHUNMI\Desktop\PROJECTS\Bincom Week-1"
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

---

## 📊 Expected Output

The program will demonstrate:
1. Singleton Pattern (Logger)
2. Dependency Injection setup
3. Factory Pattern creating items
4. Repository Pattern storing data
5. Liskov Substitution Principle with polymorphism
6. All SOLID principles in action
7. Member registration
8. Item checkout/return
9. Notification system
10. Complete log history

---

## 🧪 Testing the Code

### Unit Test Example (Future Enhancement)

```csharp
[TestClass]
public class LibraryServiceTests
{
    [TestMethod]
    public void CheckOutItem_WhenAvailable_ShouldSucceed()
    {
        // Arrange
        var mockRepository = new Mock<IRepository<LibraryItem>>();
        var mockNotification = new Mock<INotifiable>();
        var mockLogger = new Mock<ILoggable>();
        
        var service = new LibraryService(
            mockRepository.Object,
            mockNotification.Object,
            mockLogger.Object
        );
        
        // Act & Assert
        // Test implementation
    }
}
```

---

## 📚 Key Takeaways

### SOLID Principles Summary

| Principle | Key Question | Benefit |
|-----------|-------------|---------|
| **SRP** | Does this class have only ONE reason to change? | Easier maintenance |
| **OCP** | Can I add new features without modifying existing code? | Extensibility |
| **LSP** | Can I substitute derived classes for base classes? | Reliability |
| **ISP** | Am I forced to implement methods I don't need? | Flexibility |
| **DIP** | Do I depend on abstractions, not concrete classes? | Testability |

### Design Patterns Benefits

- **Singleton**: Global access, single instance
- **Factory**: Encapsulated creation logic
- **Repository**: Separated data access
- **Dependency Injection**: Loose coupling, testability

---

## 🎓 Further Learning

### Recommended Reading
1. **Clean Code** by Robert C. Martin
2. **Design Patterns: Elements of Reusable Object-Oriented Software** by Gang of Four
3. **Head First Design Patterns** by Freeman & Freeman

### Next Steps
- Add unit tests using xUnit or NUnit
- Implement more patterns (Observer, Strategy, Decorator)
- Add a database layer using Entity Framework Core
- Create a REST API using ASP.NET Core
- Add authentication and authorization

---

## 👨‍💻 Author

**Francis Gbohunmi**  
BINCOM Week-1 Project - Advanced C# OOP & Design Patterns

---

## 📝 License

This project is for educational purposes.

---

## 🤝 Contributing

Feel free to fork this project and add:
- More design patterns
- Unit tests
- Additional library features
- Database integration
- Web API layer

---

**Happy Coding! 🚀**
