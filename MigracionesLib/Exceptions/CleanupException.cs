using System;

namespace MigradorEml.Exceptions
{
    public class CleanupException : Exception
    {
        public CleanupException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
