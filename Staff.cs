namespace UniversitySystem
{
    public class Staff : AbstractMember
    {
        private string _jobTitle;
        private string _officeLocation;

        public Staff(string id, string name, string email, string jobTitle, string officeLocation)
            : base(id, name, email)
        {
            _jobTitle = jobTitle;
            _officeLocation = officeLocation;
        }

        public string JobTitle
        {
            get => _jobTitle;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _jobTitle = value;
            }
        }

        public string OfficeLocation
        {
            get => _officeLocation;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _officeLocation = value;
            }
        }

        public override string GetRole() => "Staff";

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"  Job Title: {JobTitle}");
            Console.WriteLine($"  Office: {OfficeLocation}");
        }
    }
}
