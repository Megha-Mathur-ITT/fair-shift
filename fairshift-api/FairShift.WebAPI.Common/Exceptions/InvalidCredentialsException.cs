using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Common.Exceptions;

public class InvalidCredentialsException : FairShiftException
{
    public InvalidCredentialsException()
        : base(ResponseMessages.InvalidCredentials, 401, ErrorCodes.InvalidCredentials)
    {
    }
}
