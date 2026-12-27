using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal record RankingContext(
    Shift Shift,
    IReadOnlyList<User> Volunteers,
    IReadOnlyDictionary<int, double> HoursInEventByVolunteerId)
{
    public double HoursOf(User volunteer)
    {
        return HoursInEventByVolunteerId.GetValueOrDefault(volunteer.Id);
    }
}
