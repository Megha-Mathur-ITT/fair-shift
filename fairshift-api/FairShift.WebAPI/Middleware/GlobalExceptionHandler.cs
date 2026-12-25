using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FairShift.WebAPI.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = exception is FairShiftException businessFailure
            ? ToProblem(businessFailure)
            : ToUnexpectedProblem(exception);

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private static ProblemDetails ToProblem(FairShiftException exception)
    {
        var problem = new ProblemDetails { Status = exception.StatusCode, Title = exception.Message };
        problem.Extensions["errorCode"] = exception.ErrorCode;
        if (exception is RuleViolationException ruleViolation)
        {
            problem.Extensions["reasons"] = ruleViolation.Reasons;
        }
        return problem;
    }

    private ProblemDetails ToUnexpectedProblem(Exception exception)
    {
        _logger.LogError(exception, "Unhandled exception");
        return new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = ResponseMessages.UnexpectedError
        };
    }
}
