using System;
using lolMatchupAnalyzer.Data;
using lolMatchupAnalyzer.Models;

namespace lolMatchupAnalyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MatchupRepo repo;

            // Prøv å opprette repo – hvis Data/dataDragon.json mangler får du en hyggelig feilmelding
            try
            {
                repo = new MatchupRepo();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Klarte ikke å laste champion-data fra DataDragon.");
                Console.WriteLine(ex.Message);
                Console.WriteLine("\nSjekk at 'Data/dataDragon.json' finnes og er satt til CopyToOutputDirectory=Always.");
                Console.WriteLine("\nTrykk en tast for å avslutte...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("=== League Of Legends Matchup Analyzer (DataDragon) ===\n");

            Console.WriteLine("Champions i systemet (navn, lane-placeholder, klasse):");
            foreach (var champ in repo.GetAllChampions())
            {
                // Champion.ToString() viser f.eks. "Darius (Top, Fighter)"
                Console.WriteLine($" - {champ}");
            }

            Console.WriteLine();

            Console.Write("Velg din champ (skriv navnet slik det står over): ");
            var myChampName = Console.ReadLine() ?? string.Empty;

            Console.Write("Enemy champion: ");
            var enemyChampionName = Console.ReadLine() ?? string.Empty;

            Console.Write("Hvilken Lane (Top, Jungle, Mid, Bot, Support): ");
            var laneInput = Console.ReadLine() ?? "Top";

            if (!Enum.TryParse<Lane>(laneInput, ignoreCase: true, out var lane))
            {
                Console.WriteLine("Ugyldig lane. Bruker Top som default.");
                lane = Lane.Top;
            }

            var matchup = repo.FindMatchup(myChampName, enemyChampionName, lane);

            Console.WriteLine("\n=== Resultat ===");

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
