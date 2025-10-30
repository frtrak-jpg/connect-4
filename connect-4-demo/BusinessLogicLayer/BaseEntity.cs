namespace BusinessLogicLayer;

public abstract class BaseEntity
{
    // Lets create the id's on the code, not in db
    public Guid Id { get; set; } = Guid.NewGuid();
}