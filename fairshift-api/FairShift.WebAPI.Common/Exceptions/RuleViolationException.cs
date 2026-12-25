using FairShift.WebAPI.Common.Constants;

namespace FairShift.WebAPI.Common.Exceptions;

public class RuleViolationException : FairShiftException
{
    public RuleViolationException(string message, IReadOnlyList<string> reasons)
        : base(message, 422, ErrorCodes.AssignmentRulesFailed)
    {
        Reasons = reasons;
    }

    public IReadOnlyList<string> Reasons { get; }
}
