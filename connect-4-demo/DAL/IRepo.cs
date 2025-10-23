namespace DAL;

public interface IRepo<TData>
{
    List<string> List();

    // crud
    string Save(TData data, string? id);
    TData Load(string id);
    void Delete(string id);
}