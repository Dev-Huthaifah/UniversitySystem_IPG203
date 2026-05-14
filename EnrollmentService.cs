namespace UniversitySystem
{
    public delegate void EnrollmentHandler(string studentName, string courseName);

    public class EnrollmentService
    {
        public event EnrollmentHandler? OnStudentEnrolled;

        private readonly List<string> _enrollmentLog = new();

        public void Enroll(Student student, string courseName)
        {
            if (!Validator.IsValidName(courseName))
            {
                Console.WriteLine("Invalid course name.");
                return;
            }

            _enrollmentLog.Add($"{student.Name} -> {courseName}");
            OnStudentEnrolled?.Invoke(student.Name, courseName);
        }

        public void PrintLog()
        {
            Console.WriteLine("Enrollment Log:");
            if (_enrollmentLog.Count == 0)
            {
                Console.WriteLine("  (empty)");
                return;
            }
            foreach (var entry in _enrollmentLog)
                Console.WriteLine($"  {entry}");
        }
    }
}
