using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    // Demonstrates Dependency Inversion Principle and Dependency Injection
    // Depends on abstractions (interfaces) not concrete implementations
    // Single Responsibility Principle - Only handles library business logic
    public class LibraryService : ILibraryService
    {
        private readonly IRepository<LibraryItem> _itemRepository;
        private readonly INotifiable _notificationService;
        private readonly ILoggable _logger;

        // DEPENDENCY INJECTION via Constructor
        // Dependencies are injected, making the class loosely coupled and testable
        public LibraryService(
            IRepository<LibraryItem> itemRepository,
            INotifiable notificationService,
            ILoggable logger)
        {
            _itemRepository = itemRepository ?? throw new ArgumentNullException(nameof(itemRepository));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void CheckOutItem(string itemId, string memberId)
        {
            var item = _itemRepository.GetById(itemId);
            
            if (item == null)
            {
                _logger.Log($"Item with ID {itemId} not found.");
                throw new InvalidOperationException($"Item with ID {itemId} not found.");
            }

            if (!item.IsAvailable)
            {
                _logger.Log($"Item {item.Title} is not available for checkout.");
                throw new InvalidOperationException($"Item {item.Title} is not available.");
            }

            item.CheckOut();
            _itemRepository.Update(item);
            _logger.Log($"Member {memberId} checked out {item.Title}");
            _notificationService.SendNotification(
                $"You have successfully checked out: {item.Title}",
                memberId
            );
        }

        public void ReturnItem(string itemId)
        {
            var item = _itemRepository.GetById(itemId);
            
            if (item == null)
            {
                _logger.Log($"Item with ID {itemId} not found.");
                throw new InvalidOperationException($"Item with ID {itemId} not found.");
            }

            item.Return();
            _itemRepository.Update(item);
            _logger.Log($"Item {item.Title} has been returned.");
        }

        public LibraryItem? GetItemById(string itemId)
        {
            return _itemRepository.GetById(itemId);
        }

        public IEnumerable<LibraryItem> GetAllItems()
        {
            return _itemRepository.GetAll();
        }

        public void AddItem(LibraryItem item)
        {
            _itemRepository.Add(item);
            _logger.Log($"Added new item: {item.Title}");
        }
    }
}
