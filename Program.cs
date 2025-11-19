using System;
using lolMatchupAnalyzer.Data;
using lolMatchupAnalyzer.Models;

namespace lolMatchupAnalyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var repo = new MatchupRepo();

            Console.WriteLine("=== League Of Legends Matchup Analyzer (v0) ===\n");
            Console.WriteLine("Champions i systemet:");
            foreach (var champ in repo.GetAllChampions())
            {
                Console.WriteLine($" - {champ.Name}");
            }

            
            Console.Write("Velg din champ: ");
            var myChampName = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("Enemy champion: ");
            var enemyChampionName = Console.ReadLine() ?? string.Empty;

            Console.Write("Hvilken Lane (Top, Jungle, Mid, Bot):");
            var laneInput = Console.ReadLine() ?? "Top";

            if (!Enum.TryParse<Lane>(laneInput, ignoreCase: true, out var lane))
            {
                Console.WriteLine("Ugyldig lane. Bruker Top som deffault.");
                lane = Lane.Top;
            }
            var matchup = repo.FindMatchup(myChampName, enemyChampionName, lane);
            Console.WriteLine("\n== Resultat");
            if (matchup == null)
            {
                Console.WriteLine("Ingen data for denne matchuppen enda.");
            }
            else
            {
                Console.WriteLine(matchup.ToString());
                Console.WriteLine($"\nVanskelighetsgrad: {matchup.Difficulty}");

                Console.WriteLine("\nEarly game tips:");
                Console.WriteLine(matchup.Advice.EarlyGameTips);

                Console.WriteLine("\nMid game tips:");
                Console.WriteLine(matchup.Advice.MidGameTips);

                Console.WriteLine("\nGenerelle tips:");
                Console.WriteLine(matchup.Advice.GeneralTips);
            }
            Console.WriteLine("\nTrykk en tast for å avslutte...");
            Console.ReadKey();
        }
    }
}