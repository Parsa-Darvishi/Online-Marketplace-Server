namespace OnlineMarketplace.Helpers.Errors;

public class DependedObjectCountMismatchException : Exception
{
    public string EntityName { get; }
    public string DependedEntityName { get; }
    public int InputCount { get; }
    public int DbCount { get; }
    public DependedObjectCountMismatchException(
    string entityName,
    string dependedEntityName,
    int inputCount,
    int dbCount)
    {
        EntityName = entityName;
        DependedEntityName = dependedEntityName;
        InputCount = inputCount;
        DbCount = dbCount;
    }
    public override string Message =>
    OnlineMarketplace.Helpers.Source.ErrorMessages.DependedObjectCountMismatch(
        DependedEntityName,
        EntityName,
        InputCount,
        DbCount
    );
}
