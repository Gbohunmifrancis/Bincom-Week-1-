using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    // Repository Pattern Implementation
    // Demonstrates Single Responsibility Principle - Only handles data access
    public class LibraryItemRepository : IRepository<LibraryItem>, ISearchable<LibraryItem>
    {
        // In-memory storage (in production, this would be a database)
        private readonly List<LibraryItem> _items;

        public LibraryItemRepository()
        {
            _items = new List<LibraryItem>();
        }

        // IRepository implementation
        public LibraryItem? GetById(string id)
        {
            return _items.FirstOrDefault(item => item.Id == id);
        }

        public IEnumerable<LibraryItem> GetAll()
        {
            return _items.AsReadOnly();
        }

        public void Add(LibraryItem entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (_items.Any(item => item.Id == entity.Id))
                throw new InvalidOperationException($"Item with ID {entity.Id} already exists.");

            _items.Add(entity);
        }

        public void Update(LibraryItem entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var existingItem = GetById(entity.Id);
            if (existingItem == null)
                throw new InvalidOperationException($"Item with ID {entity.Id} not found.");

            _items.Remove(existingItem);
            _items.Add(entity);
        }

        public void Delete(string id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        // ISearchable implementation
        public IEnumerable<LibraryItem> Search(Func<LibraryItem, bool> predicate)
        {
            return _items.Where(predicate).ToList();
        }
    }
}
