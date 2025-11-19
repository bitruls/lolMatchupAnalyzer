namespace lolMatchupAnalyzer.Models
{ 
    public class Matchup
    {
        public Champion MyChampion { get; }
        public Champion EnemyChampion { get; }
        public Lane Lane { get; }
        public MatchupDifficulty Difficulty { get; }
        public MatchupAdvice Advice { get; }

        public Matchup(Champion myChampion, Champion enemyChampion, Lane lane, MatchupDifficulty difficulty, MatchupAdvice advice)
        {
            MyChampion = myChampion;
            EnemyChampion = enemyChampion;
            Lane = lane;    
            Difficulty = difficulty;    
            Advice = advice;
        }

        public override string ToString()
        {
            return $"{MyChampion.Name} vs {EnemyChampion.Name} on {Lane} - {Difficulty}";
        }    
        
    }
}