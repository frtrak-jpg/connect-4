namespace DAL;

public interface IRepo<TData>
{
    List<(string id, string description)> List();
    Task<List<(string id, string description)>> ListAsync();

    // crud
    string Save(TData data);
    TData Load(string id);
    void Delete(string id);
}