using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace FairShift.WebAPI.Extensions;

internal sealed class OpenApiExamples : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        var path = context.Description.RelativePath ?? string.Empty;
        var method = context.Description.HttpMethod ?? string.Empty;
        ApplyExample(operation, method, path);
        return Task.CompletedTask;
    }

    private static void ApplyExample(OpenApiOperation operation, string method, string path)
    {
        if (Is(method, path, "POST", "api/auth/login"))
        {
            SetRequestExample(operation, """{"email":"anita@fairshift.demo","password":"Password123!"}""");
            SetResponseExample(operation, "200", LoginExample);
            return;
        }

        if (Is(method, path, "POST", "api/auth/register"))
        {
            SetRequestExample(operation, """{"name":"New Member","email":"member@example.com","password":"Password123!"}""");
            return;
        }

        if (Is(method, path, "POST", "api/shifts/{shiftId}/assignments"))
        {
            SetRequestExample(operation, """{"volunteerId":3}""");
            return;
        }

        if (Is(method, path, "PUT", "api/rule-settings"))
        {
            SetRequestExample(
                operation,
                """{"maxHoursPerDay":8,"minRestGapMinutes":30,"reminderLeadHours":24,"acceptWithinHours":24}""");
            return;
        }

        if (Is(method, path, "GET", "api/audit-logs"))
        {
            SetResponseExample(operation, "200", AuditLogExample);
        }
    }

    private static bool Is(string method, string path, string expectedMethod, string expectedPath)
    {
        return string.Equals(method, expectedMethod, StringComparison.OrdinalIgnoreCase)
            && path.Equals(expectedPath, StringComparison.OrdinalIgnoreCase);
    }

    private static void SetRequestExample(OpenApiOperation operation, string json)
    {
        if (operation.RequestBody?.Content is null)
        {
            return;
        }

        foreach (var mediaType in operation.RequestBody.Content.Values)
        {
            mediaType.Example = JsonNode.Parse(json);
        }
    }

    private static void SetResponseExample(OpenApiOperation operation, string statusCode, string json)
    {
        if (operation.Responses is null
            || !operation.Responses.TryGetValue(statusCode, out var response)
            || response.Content is null)
        {
            return;
        }

        foreach (var mediaType in response.Content.Values)
        {
            mediaType.Example = JsonNode.Parse(json);
        }
    }

    private const string LoginExample =
        """
        {"token":"eyJhbGciOiJIUzI1NiJ9.example","expiresAt":"2026-12-27T14:00:00Z","userId":1,"name":"Anita Rao","isPlatformAdmin":true,"eventMemberships":[]}
        """;

    private const string AuditLogExample =
        """
        [{"auditLogId":1,"createdAt":"2026-12-27T09:51:30Z","actorUserId":2,"actorName":"Karan Mehta","action":"AssignmentCreated","entityType":"Assignment","entityId":"46","details":"{\"volunteerId\":3}"}]
        """;
}
