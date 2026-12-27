using FairShift.WebAPI.Repository.Entities;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal record RankingContext(
    Shift Shift,
    IReadOnlyList<User> Volunteers,
    IReadOnlyDictionary<int, double> HoursInEventByVolunteerId);
