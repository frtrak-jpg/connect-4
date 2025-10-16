namespace DataAccessLayer;
// either Game or Config
public interface IRepository<TData> //need to switch them around with db and with file system
{
    List<string> List();
    // crud
    string Save(TData data);
    TData Load(string id);
    void Delete(string id);
}