using FairShift.WebAPI.Service.Services.Security;

namespace FairShift.WebAPI.Test.Fakes;

internal class PlainTextPasswordHasher : IPasswordHasher
{
    private const string Prefix = "hashed:";

    public string Hash(string password) => Prefix + password;

    public bool Verify(string password, string passwordHash) => passwordHash == Prefix + password;
}
