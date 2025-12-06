namespace lolMatchupAnalyzer.Models
{
    public class Champion
    {
        public string Name { get; }
        public Role PrimaryRole { get; }
        public ChampionClass Class { get; }

        public Champion(string name, Role primaryRole, ChampionClass championClass)
        {
            Name = name;
            PrimaryRole = primaryRole;
            Class = championClass;
        }

        public override string ToString()
        {
            return $"{Name} ({PrimaryRole}, {Class})";
        }
    }
}