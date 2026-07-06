namespace LeagueManager.Application.DTOs.Common
{
    public interface ICollectionResponse<T>
    {
        IReadOnlyList<T> Items { get; init; }
    }
}
