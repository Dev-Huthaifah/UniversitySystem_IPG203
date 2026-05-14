namespace UniversitySystem
{
    public class Professor : AbstractMember
    {
        private string _department;
        private int _yearsOfExperience;

        public Professor(string id, string name, string email, string department, int yearsOfExperience)
            : base(id, name, email)
        {
            _department = department;
            YearsOfExperience = yearsOfExperience;
        }

        public string Department
        {
            get => _department;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _department = value;
            }
        }

        public int YearsOfExperience
        {
            get => _yearsOfExperience;
            set
            {
                if (value >= 0)
                    _yearsOfExperience = value;
            }
        }

        public override string GetRole() => "Professor";

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"  Department: {Department}");
            Console.WriteLine($"  Experience: {YearsOfExperience} years");
        }
    }
}
