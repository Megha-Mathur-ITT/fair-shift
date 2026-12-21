namespace FairShift.WebAPI.Common.Exceptions;

public class BusinessRuleException : FairShiftException
{
    public BusinessRuleException(string message, string errorCode)
        : base(message, 400, errorCode)
    {
    }
}
