using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    // Demonstrates Dependency Inversion Principle and Dependency Injection
    // Single Responsibility Principle - Only handles member business logic
    public class MemberService : IMemberService
    {
        private readonly IRepository<Member> _memberRepository;
        private readonly INotifiable _notificationService;
        private readonly ILoggable _logger;

        // DEPENDENCY INJECTION via Constructor
        public MemberService(
            IRepository<Member> memberRepository,
            INotifiable notificationService,
            ILoggable logger)
        {
            _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void RegisterMember(Member member)
        {
            if (member == null)
                throw new ArgumentNullException(nameof(member));

            _memberRepository.Add(member);
            _logger.Log($"Registered new member: {member.Name} ({member.Email})");
            _notificationService.SendNotification(
                $"Welcome to the library, {member.Name}! Your membership is now active.",
                member.Email
            );
        }

        public Member? GetMemberById(string memberId)
        {
            return _memberRepository.GetById(memberId);
        }

        public IEnumerable<Member> GetAllMembers()
        {
            return _memberRepository.GetAll();
        }
    }
}
