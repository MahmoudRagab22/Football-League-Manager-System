
using LeagueManager.Domain.Entities.Marker;

namespace LeagueManager.Domain.Entities.Common
{
    public abstract class BaseEntity : IEntity
    {
        public Guid Id { get; protected set; }
    }
}
