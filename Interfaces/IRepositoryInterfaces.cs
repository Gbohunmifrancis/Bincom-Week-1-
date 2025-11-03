using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    // Interface Segregation Principle - Small, focused interfaces
    // Instead of one large interface, we have multiple specific interfaces

    // Base repository interface
    public interface IRepository<T> where T : class
    {
        T? GetById(string id);
        IEnumerable<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(string id);
    }

    // Specific search capability
    public interface ISearchable<T>
    {
        IEnumerable<T> Search(Func<T, bool> predicate);
    }

    // Specific notification capability
    public interface INotifiable
    {
        void SendNotification(string message, string recipient);
    }

    // Specific logging capability
    public interface ILoggable
    {
        void Log(string message);
    }

    // Specific email capability
    public interface IEmailService
    {
        void SendEmail(string to, string subject, string body);
    }

    // Specific SMS capability
    public interface ISMSService
    {
        void SendSMS(string phoneNumber, string message);
    }
}
