using FairShift.WebAPI.Repository.Enums;

namespace FairShift.WebAPI.Service.Services.Strategies;

internal interface IMatchingStrategyFactory
{
    IMatchingStrategy Create(MatchingStrategyType type);
}
