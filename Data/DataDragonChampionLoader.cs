using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using lolMatchupAnalyzer.Models;

namespace lolMatchupAnalyzer.Data
{
    public class DataDragonChampionLoader
    {
        private readonly string _jsonPath;

        public DataDragonChampionLoader(string jsonPath)
        {
            _jsonPath = jsonPath;
        }

        public List<Champion> LoadChampions()
        {
            if (!File.Exists(_jsonPath))
            {
                throw new FileNotFoundException($"Fant ikke DataDragon-fil på '{_jsonPath}'.");
            }

            var json = File.ReadAllText(_jsonPath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var root = JsonSerializer.Deserialize<DataDragonRoot>(json, options)
                       ?? new DataDragonRoot();

            var champions = new List<Champion>();

            foreach (var entry in root.data.Values)
            {
                // Bruk første tag som "primærklasse" (Fighter, Mage, etc.)
                var mainTag = entry.tags.FirstOrDefault();
                var champClass = MapTagToChampionClass(mainTag);

                // Lane har vi ikke her – bruker midlertidig Top (bruker velger lane i UI)
                var defaultRole = Role.Top;

                champions.Add(new Champion(entry.name, defaultRole, champClass));
            }

            return champions
                .OrderBy(c => c.Name)
                .ToList();
        }

        private ChampionClass MapTagToChampionClass(string? tag)
        {
            return tag switch
            {
                "Fighter"  => ChampionClass.Fighter,
                "Mage"     => ChampionClass.Mage,
                "Assassin" => ChampionClass.Assassin,
                "Tank"     => ChampionClass.Tank,
                "Marksman" => ChampionClass.Marksman,
                "Support"  => ChampionClass.Support,
                _          => ChampionClass.Unknown
            };
        }
    }
}
