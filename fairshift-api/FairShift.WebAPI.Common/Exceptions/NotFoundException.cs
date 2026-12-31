using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Common.Exceptions;

public class NotFoundException : FairShiftException
{
    public NotFoundException(string message)
        : base(message, 404, ErrorCodes.NotFound)
    {
    }
}
