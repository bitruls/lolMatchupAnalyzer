using System.Collections.Generic;

namespace lolMatchupAnalyzer.Data
{
    // Rotobjektet i dataDragon.json
    public class DataDragonRoot
    {
        public Dictionary<string, DataDragonChampion> data { get; set; } = new Dictionary<string, DataDragonChampion>();
    }

    // Champion-del av Json
    public class DataDragonChampion
    {
        public string id { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public List<string> tags { get; set; } = new List<string>();
    }
}