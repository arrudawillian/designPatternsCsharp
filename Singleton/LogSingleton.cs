namespace Singleton
{
    public class LogSingleton
    {
        private static LogSingleton _instance;

        private LogSingleton()
        {
            // Private constructor to prevent instantiation
        }

        public static LogSingleton GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new LogSingleton();
                }
                return _instance;
            }
        }

        public void Write(string message)
        {
            // Log the message to a file or console
            Console.WriteLine(message);
        }

    }
}
