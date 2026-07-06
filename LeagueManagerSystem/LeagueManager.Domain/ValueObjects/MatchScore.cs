using LeagueManager.Domain.Entities.Marker;

namespace LeagueManager.Domain.ValueObjects
{
    public record MatchScore : IValueObject
    {
        public int HomeGoals { get; init; }
        public int AwayGoals { get; init; }

        private MatchScore(int homeGoals, int awayGoals)
        {
            HomeGoals = homeGoals;
            AwayGoals = awayGoals;
        }

        public static MatchScore Create(int homeGoals, int awayGoals)
        {
            if (homeGoals < 0 || awayGoals < 0)
                throw new Exception("Goals cannot be negative");

            return new MatchScore(homeGoals, awayGoals);
        }

        public bool IsDraw() => HomeGoals == AwayGoals;

        public bool HomeWon() => HomeGoals > AwayGoals;

        public bool AwayWon() => AwayGoals > HomeGoals;

        public int GoalDifference() => HomeGoals - AwayGoals;

        public int TotalGoals() => HomeGoals + AwayGoals;
    }
}