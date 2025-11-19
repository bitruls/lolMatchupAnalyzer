namespace lolMatchupAnalyzer.Models
{
    public class Champion
    {
        public string Name { get; }
        public Role PrimaryRole { get; }

        public Champion(string name, Role primaryRole)
        {
            Name = name;
            PrimaryRole = primaryRole;
        }

        public override string ToString()
        {
            return $"{Name} ({PrimaryRole})";
        }
    }
}