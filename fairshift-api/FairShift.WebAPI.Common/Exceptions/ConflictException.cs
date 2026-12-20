using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Common.Exceptions;

public class ConflictException : FairShiftException
{
    public ConflictException(string message, string errorCode = ErrorCodes.Conflict)
        : base(message, 409, errorCode)
    {
    }
}
