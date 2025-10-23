namespace DAL;

public interface IRepo<TData>
{
    List<string> List();

    // crud
    string Save(TData data);
    TData Load(string id);
    void Delete(string id);
}