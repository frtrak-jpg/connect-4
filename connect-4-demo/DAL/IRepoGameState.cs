namespace DAL;

public interface IRepoGameState<TData>
{
    TData Load(string id, int? moveCount);
    string Save(TData data);
    void Delete(string id);
    List<(string id, string description)> List();

}