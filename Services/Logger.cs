using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    // SINGLETON PATTERN
    // Ensures only one instance of the logger exists throughout the application
    // Thread-safe implementation using Lazy<T>
    public sealed class Logger : ILoggable
    {
        private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());
        private readonly List<string> _logs;

        // Private constructor prevents external instantiation
        private Logger()
        {
            _logs = new List<string>();
        }

        // Public property to access the singleton instance
        public static Logger Instance => _instance.Value;

        public void Log(string message)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            _logs.Add(logEntry);
            Console.WriteLine(logEntry);
        }

        public IEnumerable<string> GetLogs()
        {
            return _logs.AsReadOnly();
        }

        public void ClearLogs()
        {
            _logs.Clear();
        }
    }
}
