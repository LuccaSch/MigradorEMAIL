using System;
using MigradorEml.Contracts.Interfaces;

namespace MigradorEml.Utils
{
    public class ConsoleLogger : ILogger
    {
        public void Info(string message)
        {
            Console.WriteLine("[INFO] " + message);
        }

        public void Warning(string message)
        {
            Console.WriteLine("[WARN] " + message);
        }

        public void Error(string message)
        {
            Console.WriteLine("[ERROR] " + message);
        }

        public void Error(string message, Exception ex)
        {
            Console.WriteLine("[ERROR] " + message);
            Console.WriteLine(ex.Message);
        }
    }
}
