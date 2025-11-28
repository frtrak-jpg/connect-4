namespace DAL;

public interface Repop<TData>
{
    List<(string id, string description)> List();
    string Save(TData data);
    void Delete(string id);
}