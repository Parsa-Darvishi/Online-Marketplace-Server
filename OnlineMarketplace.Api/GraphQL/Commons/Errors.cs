namespace OnlineMarketplace.Api.GraphQL.Commons;

public record NotFoundError(string Message);

public record ArgumentError(string Message) { }

public record UnknownError(string Message) { }

public record InvalidNameError(string Message) { }
public record RestrictedChangeError(string Message);

public record UniqueFieldValueError(string Message);
public record NotExistRecordError(string Message);
