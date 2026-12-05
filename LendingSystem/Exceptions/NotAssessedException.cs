using System;

namespace LendingSystem.Calculators
{
    public class NotAssessedException : Exception
    {
        public NotAssessedException(string message)
            : base(message)
        {
        }
    }
}