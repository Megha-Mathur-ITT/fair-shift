namespace FairShift.WebAPI.Common.Exceptions;

public abstract class FairShiftException : Exception
{
    protected FairShiftException(string message, int statusCode, string errorCode)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }

    public int StatusCode { get; }
    public string ErrorCode { get; }
}
