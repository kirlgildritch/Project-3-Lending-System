using System;

namespace LendingSystem.Exceptions
{
    public class NotAssessedException : Exception
    {
        public NotAssessedException(string message)
            : base(message)   
        {
        }
    }
}