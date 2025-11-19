
namespace lolMatchupAnalyzer.Models
{
    public class MatchupAdvice
    {
        public string EarlyGameTips { get; }
        public string MidGameTips { get; }
        public string GeneralTips { get; }

        public MatchupAdvice(string earlyGameTips, string midGameTips, string generalTips)
        {
            EarlyGameTips = earlyGameTips;
            MidGameTips = midGameTips;
            GeneralTips = generalTips;
        }
    }
}
