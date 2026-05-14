using System.Text.RegularExpressions;

namespace UniversitySystem
{
    public static class Validator
    {
        public static bool IsValidEmail(string email)
            => !string.IsNullOrWhiteSpace(email)
            && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public static bool IsValidId(string id)
            => !string.IsNullOrWhiteSpace(id) && id.Length >= 4;

        public static bool IsValidGrade(double grade)
            => grade >= 0.0 && grade <= 100.0;

        public static bool IsValidName(string name)
            => !string.IsNullOrWhiteSpace(name) && name.Length >= 2;
    }
}
