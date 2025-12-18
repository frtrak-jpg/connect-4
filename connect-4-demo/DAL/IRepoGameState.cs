using BusinessLogicLayer;

namespace DAL;

public interface IRepoGameState<TData>
{
    Task<GameState> LoadAsync(string id, int? moveCount);
    Task<string> SaveAsync(TData domain, string? gameName, string? id);
    Task DeleteAsync(string id);
    Task<List<(string id, string description)>> ListAsync();

}