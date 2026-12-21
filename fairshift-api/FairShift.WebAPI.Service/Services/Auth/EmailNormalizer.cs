namespace FairShift.WebAPI.Service.Services.Auth;

internal static class EmailNormalizer
{
    public static string Normalize(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
