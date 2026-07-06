using LeagueManager.Domain.Entities.Marker;

namespace LeagueManager.Domain.ValueObjects
{
    public record PlayerContract : IValueObject
    {
        public DateTime StartDate { get; init; }
        public DateTime? EndDate { get; init; }
        public decimal SalaryPerMonth { get; init; }

        private PlayerContract(
            DateTime startDate,
            DateTime? endDate,
            decimal salaryPerMonth)
        {
            StartDate = startDate;
            EndDate = endDate;
            SalaryPerMonth = salaryPerMonth;
        }

        public static PlayerContract Create(
            DateTime startDate,
            DateTime? endDate,
            decimal salary)
        {
            if (salary <= 0)
                throw new Exception("Salary must be greater than zero");

            if (endDate is not null && endDate <= startDate)
                throw new Exception("Invalid contract dates");

            return new PlayerContract(startDate, endDate, salary);
        }
    }

}
