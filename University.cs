namespace UniversitySystem
{
    public class University
    {
        private readonly string _universityName;
        private readonly List<AbstractMember> _members = new();

        public University(string name)
        {
            _universityName = name;
        }

        public string UniversityName => _universityName;
        public int MemberCount => _members.Count;

        public void AddMember(AbstractMember member)
        {
            if (member != null)
                _members.Add(member);
        }

        public void DisplayAllMembers()
        {
            Console.WriteLine($"{_universityName} - Member Directory");
            foreach (AbstractMember member in _members)
                member.DisplayDetails();
            Console.WriteLine($"Total members: {AbstractMember.TotalMembers}");
        }

        public List<T> GetMembersOfType<T>() where T : AbstractMember
            => _members.OfType<T>().ToList();
    }
}
