using System.Collections.Generic;
using System.Linq;
using lolMatchupAnalyzer.Models;

namespace lolMatchupAnalyzer.Data
{
    public class MatchupRepo
    {
        private readonly List<Champion> _champions = new();
        private readonly List<Matchup> _matchups = new();

        public MatchupRepo()
        {
            SeedChampions();
            SeedMatchups();
        }

        private void SeedChampions()
        {
            _champions.Add(new Champion("Darius", Role.Top));
            _champions.Add(new Champion("Garen", Role.Top));
            _champions.Add(new Champion("Zed", Role.Mid));
            _champions.Add(new Champion("Lux", Role.Mid));
            _champions.Add(new Champion("Vayne", Role.Adc));
            _champions.Add(new Champion("Caitlyn", Role.Adc));
            _champions.Add(new Champion("Thresh", Role.Support));
            _champions.Add(new Champion("Malphite", Role.Support));
            // skal legge til flere - finne et sted å importere fra, sleppe å legge inn manuelt
        }

        private Champion GetChampion(string name)
        {
            return _champions.First(c=> c.Name.ToLower() == name.ToLower());
        }

        private void SeedMatchups()
        {
            // eks. darius garen top
            _matchups.Add(new Matchup(
                myChampion: GetChampion("Darius"),
                enemyChampion: GetChampion("Garen"),
                lane: Lane.Top,
                difficulty: MatchupDifficulty.Even,
                advice: new MatchupAdvice(
                    earlyGameTips: "Abuse sterk lvl 1 med passive, kanseler han fra xp. Men ta hensyn til hans passive healing",
                    midGameTips: "Prøv å force fights, da han outscaler deg. Roam hvis han free farmer under turret",
                    generalTips: "Bygg anti-armor, og attack han ofte for å hindre passive healing"
                )
            ));
        }
        public IEnumerable<Champion> GetAllChampions()
        { return _champions.OrderBy(c => c.Name);
        }

        public Matchup? FindMatchup(string myChampionName, string enemyChampionName, Lane lane)
        {
            return _matchups.FirstOrDefault(m =>
                m.MyChampion.Name.ToLower() == myChampionName.ToLower() &&
                m.EnemyChampion.Name.ToLower() == enemyChampionName.ToLower() &&
                m.Lane == lane);

        }
    }
}