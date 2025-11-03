using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    // Repository Pattern Implementation
    // Demonstrates Single Responsibility Principle - Only handles member data access
    public class MemberRepository : IRepository<Member>, ISearchable<Member>
    {
        private readonly List<Member> _members;

        public MemberRepository()
        {
            _members = new List<Member>();
        }

        public Member? GetById(string id)
        {
            return _members.FirstOrDefault(m => m.Id == id);
        }

        public IEnumerable<Member> GetAll()
        {
            return _members.AsReadOnly();
        }

        public void Add(Member entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (_members.Any(m => m.Id == entity.Id))
                throw new InvalidOperationException($"Member with ID {entity.Id} already exists.");

            _members.Add(entity);
        }

        public void Update(Member entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var existingMember = GetById(entity.Id);
            if (existingMember == null)
                throw new InvalidOperationException($"Member with ID {entity.Id} not found.");

            _members.Remove(existingMember);
            _members.Add(entity);
        }

        public void Delete(string id)
        {
            var member = GetById(id);
            if (member != null)
            {
                _members.Remove(member);
            }
        }

        public IEnumerable<Member> Search(Func<Member, bool> predicate)
        {
            return _members.Where(predicate).ToList();
        }
    }
}
