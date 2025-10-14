using HotChocolate;

namespace OnlineMarketplace.Helpers.Errors;

public class GraphQLErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Exception is UniqueIndexValidationException uniqeEx)
        {
            return error.WithException(uniqeEx);
        }
        else if (error.Exception is DeleteConflictException deleteEx)
        {
            return error.WithMessage(deleteEx.Message);
        }
        else if (error.Exception is UnAuthorizedException unAuthEx)
        {
            return error.WithMessage(unAuthEx.Message);
        }
        else if (error.Exception is RestrictedDeleteException restricExcep)
        {
            return error.WithMessage(restricExcep.Message);
        }
        else if (error.Exception is NotFoundException notFoundEx)
        {
            return error.WithMessage(notFoundEx.Message);
        }
        else if (error.Exception is EmptyOrNullException emptOrNulExep)
        {
            return error.WithMessage(emptOrNulExep.Message);
        }
        else if (error.Exception is InvalidNameException InvEx)
        {
            return error.WithMessage(InvEx.Message);
        }
        else if (error.Exception is InvalidEnumValueException invValEx)
        {
            return error.WithMessage(invValEx.Message);
        }

            return error;
    }
}
