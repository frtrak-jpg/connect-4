namespace DAL;

public interface IRepo<TData>
{
    List<(string id, string description)> List();

    // crud
    string Save(TData data);
    TData Load(string id);
    void Delete(string id);
}