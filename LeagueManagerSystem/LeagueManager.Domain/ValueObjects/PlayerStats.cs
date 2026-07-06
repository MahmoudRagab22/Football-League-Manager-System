using LeagueManager.Domain.Entities.Marker;

namespace LeagueManager.Domain.ValueObjects
{
    public record PlayerStats : IValueObject
    {
        public int Appearances { get; init; }
        public int Goals { get; init; }
        public int Assists { get; init; }

        private PlayerStats(int appearances, int goals, int assists)
        {
            Appearances = appearances;
            Goals = goals;
            Assists = assists;
        }

        public static PlayerStats Create(int appearances, int goals, int assists)
        {
            if (appearances < 0)
                throw new Exception("Appearances cannot be negative");

            if (goals < 0)
                throw new Exception("Goals cannot be negative");

            if (assists < 0)
                throw new Exception("Assists cannot be negative");

            if (appearances == 0 && (goals > 0 || assists > 0))
                throw new Exception("Player cannot have goals without appearances");

            return new PlayerStats(appearances, goals, assists);
        }
    }

}
