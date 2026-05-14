namespace UniversitySystem
{
    public class Student : AbstractMember
    {
        private double _gpa;
        private readonly List<string> _enrolledCourses = new();

        public Student(string id, string name, string email, double gpa)
            : base(id, name, email)
        {
            GPA = gpa;
        }

        public double GPA
        {
            get => _gpa;
            set
            {
                if (Validator.IsValidGrade(value))
                    _gpa = value;
            }
        }

        public IReadOnlyList<string> EnrolledCourses => _enrolledCourses.AsReadOnly();

        public void AddCourse(string course)
        {
            if (!string.IsNullOrWhiteSpace(course))
                _enrolledCourses.Add(course);
        }

        public override string GetRole() => "Student";

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"  GPA: {GPA:F2}");
            Console.WriteLine($"  Courses: {string.Join(", ", _enrolledCourses)}");
        }
    }
}
