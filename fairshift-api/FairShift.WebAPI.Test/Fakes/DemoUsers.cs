using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Test.Fakes;

internal static class DemoUsers
{
    public const string Password = "Password123!";

    public static readonly Event TechFest = DemoEvents.TechFest();

    public static User Anita() => new()
    {
        Id = 1,
        Name = "Anita Rao",
        Email = "anita@fairshift.demo",
        PasswordHash = new PlainTextPasswordHasher().Hash(Password),
        IsPlatformAdmin = true,
        AccountStatus = AccountStatus.Active
    };

    public static User Karan() => CreateMember(10, "Karan Mehta", "karan@fairshift.demo", EventRole.Coordinator);

    public static User Rahul() => CreateMember(11, "Rahul Sharma", "rahul@fairshift.demo", EventRole.Volunteer);

    public static User Inactive() => new()
    {
        Id = 12,
        Name = "Inactive User",
        Email = "inactive@fairshift.demo",
        PasswordHash = new PlainTextPasswordHasher().Hash(Password),
        AccountStatus = AccountStatus.Inactive
    };

    public static User PriyaWithoutRoles() => new()
    {
        Id = 13,
        Name = "Priya Nair",
        Email = "priya@fairshift.demo",
        PasswordHash = new PlainTextPasswordHasher().Hash(Password),
        AccountStatus = AccountStatus.Active
    };

    private static User CreateMember(int id, string name, string email, EventRole role)
    {
        var user = new User
        {
            Id = id,
            Name = name,
            Email = email,
            PasswordHash = new PlainTextPasswordHasher().Hash(Password),
            AccountStatus = AccountStatus.Active
        };
        user.EventMemberships.Add(new EventMember
        {
            EventId = TechFest.Id,
            Event = TechFest,
            UserId = id,
            User = user,
            Role = role
        });
        return user;
    }
}
