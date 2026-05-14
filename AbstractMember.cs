namespace UniversitySystem
{
    public abstract class AbstractMember : IUniversityMember
    {
        private readonly string _id;
        private string _name;
        private string _email;

        public static int TotalMembers { get; private set; } = 0;

        protected AbstractMember(string id, string name, string email)
        {
            _id = id;
            _name = name;
            _email = email;
            TotalMembers++;
        }

        public string Id => _id;

        public string Name
        {
            get => _name;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _name = value;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (Validator.IsValidEmail(value))
                    _email = value;
            }
        }

        public abstract string GetRole();

        public string GetInfo()
            => $"[{GetRole()}] ID: {Id} | Name: {Name} | Email: {Email}";

        public virtual void DisplayDetails()
            => Console.WriteLine(GetInfo());
    }
}
