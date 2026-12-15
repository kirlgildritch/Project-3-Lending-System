using System;
using System.Linq;

namespace LendingSystem.Models
{
    public static class PersonNameFormatter
    {
        public static string Format(string firstName, string middleName, string lastName)
        {
            return string.Join(" ", new[] { firstName, middleName, lastName }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => string.Join(" ", value.Split(
                    new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))));
        }
    }
}
