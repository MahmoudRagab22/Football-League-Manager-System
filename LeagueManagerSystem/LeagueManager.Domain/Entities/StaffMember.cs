using LeagueManager.Domain.Entities.Common;
using LeagueManager.Domain.Enums;

namespace LeagueManager.Domain.Entities
{
    public class StaffMember : BaseEntity
    {
        public string FullName { get; private set; } = string.Empty;
        public StaffRole Role { get; private set; }

        private StaffMember() { }

        internal StaffMember(string fullName, StaffRole role)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("Name is required");

            if (!Enum.IsDefined(typeof(StaffRole), role))
                throw new Exception("Invalid role");

            Id = Guid.NewGuid();
            FullName = fullName.Trim();
            Role = role;
        }
    }
}
