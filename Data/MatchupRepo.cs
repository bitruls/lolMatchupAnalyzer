using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using lolMatchupAnalyzer.Models;

namespace lolMatchupAnalyzer.Data
{
    public class MatchupRepo
    {
        private readonly List<Champion> _champions;
        private readonly List<Matchup> _matchups = new();

        public MatchupRepo()
        {
            _champions = LoadChampionsFromDataDragon();
            SeedMatchups();
        }

        
        /// Leser alle champions fra Data/dataDragon.json ved hjelp av DataDragonChampionLoader.
        
        private List<Champion> LoadChampionsFromDataDragon()
        {
            // BaseDirectory peker på bin/Debug/netX/ normalt
            var basePath = AppContext.BaseDirectory;
            var jsonPath = Path.Combine(basePath, "Data", "dataDragon.json");

            var loader = new DataDragonChampionLoader(jsonPath);
            return loader.LoadChampions();
        }

        
        /// Henter en champion fra den lastede champion-listen, eller kaster hvis den ikke finnes.
        
        private Champion GetChampion(string name)
        {
            var champ = _champions
                .FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (champ == null)
            {
                throw new InvalidOperationException(
                    $"Finner ikke champion med navn '{name}' i DataDragon-dataen.");
            }

            return champ;
        }

        /// Hardkoder noen få matchups oppå DataDragon-champions.
        
        
        private void SeedMatchups()
        {
            // Eksempel: Darius vs Garen top
            _matchups.Add(new Matchup(
                myChampion: GetChampion("Darius"),
                enemyChampion: GetChampion("Garen"),
                lane: Lane.Top,
                difficulty: MatchupDifficulty.Even,
                advice: new MatchupAdvice(
                    earlyGameTips: "Abuse level 1–3 med Q og auto-attacks, men respekter Garen sin passive regen.",
                    midGameTips: "Prøv å få lead før han stakker armor. Roam hvis han bare farm’er under tower.",
                    generalTips: "Ikke ta lange trades i store waves. Bygg litt armor tidlig."
                )
            ));

            // Eksempel: Yasuo vs Zed mid
            _matchups.Add(new Matchup(
                myChampion: GetChampion("Yasuo"),
                enemyChampion: GetChampion("Zed"),
                lane: Lane.Mid,
                difficulty: MatchupDifficulty.Hard,
                advice: new MatchupAdvice(
                    earlyGameTips: "Respekter level 3–6 fra Zed. Farm trygt og bruk wind wall smart mot Q.",
                    midGameTips: "Kjøp defensive items tidlig (f.eks. Plated Steelcaps). Track shadows.",
                    generalTips: "Teamfights er ofte bedre for deg enn 1v1. Ping når han roamer."
                )
            ));
        }

      
        /// Returnerer alle champions (fra DataDragon), sortert alfabetisk.
        public IEnumerable<Champion> GetAllChampions()
        {
            return _champions.OrderBy(c => c.Name);
        }

        
        /// Finner en matchup basert på mine/fiendens champion-navn og lane.
        /// Returnerer null hvis vi ikke har definert en matchup.
        
        public Matchup? FindMatchup(string myChampionName, string enemyChampionName, Lane lane)
        {
            return _matchups.FirstOrDefault(m =>
                m.MyChampion.Name.Equals(myChampionName, StringComparison.OrdinalIgnoreCase) &&
                m.EnemyChampion.Name.Equals(enemyChampionName, StringComparison.OrdinalIgnoreCase) &&
                m.Lane == lane);
        }
    }
}
