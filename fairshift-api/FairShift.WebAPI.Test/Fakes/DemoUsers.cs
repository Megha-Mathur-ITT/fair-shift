using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Test.Fakes;

internal static class DemoUsers
{
    public const string Password = "Password123!";

    public static readonly Event TechFest = new() { Id = 1, Title = "Tech Fest 2027" };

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
