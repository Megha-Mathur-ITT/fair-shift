using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Common.Exceptions;

public class AccountInactiveException : FairShiftException
{
    public AccountInactiveException()
        : base(ResponseMessages.AccountInactive, 403, ErrorCodes.AccountInactive)
    {
    }
}
