namespace DAL;

public interface IRepoGameConfig<TData>
{
    Task<List<(string id, string description)>> ListAsync();
    Task<TData> LoadAsync(string id);
    Task<string> SaveAsync(TData data);
    Task DeleteAsync(string id);
}