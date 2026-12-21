using FairShift.WebAPI.Common.Constants;
using FairShift.WebAPI.Common.Exceptions;
using FairShift.WebAPI.Repository.Entities;
using FairShift.WebAPI.Repository.Enums;
using FairShift.WebAPI.Repository.Models.ResponseModels;
using FairShift.WebAPI.Repository.Repository;

namespace FairShift.WebAPI.Service.Services.Events;

internal class EventMembershipService : IEventMembershipService
{
    private readonly IEventRepository _eventRepository;
    private readonly IEventMemberRepository _eventMemberRepository;
    private readonly IUserRepository _userRepository;
    private readonly TimeProvider _timeProvider;

    public EventMembershipService(
        IEventRepository eventRepository,
        IEventMemberRepository eventMemberRepository,
        IUserRepository userRepository,
        TimeProvider timeProvider)
    {
        _eventRepository = eventRepository;
        _eventMemberRepository = eventMemberRepository;
        _userRepository = userRepository;
        _timeProvider = timeProvider;
    }

    public async Task<EventMembershipResponse> GrantMembershipAsync(int eventId, int userId, EventRole role)
    {
        var openEvent = await GetOpenEventAsync(eventId);
        await EnsureUserExistsAsync(userId);

        var membership = await _eventMemberRepository.FindByEventAndUserAsync(eventId, userId);
        if (membership is null)
        {
            _eventMemberRepository.Add(CreateMembership(eventId, userId, role));
        }
        else
        {
            membership.Role = role;
        }

        await _eventMemberRepository.SaveChangesAsync();
        return new EventMembershipResponse(openEvent.Id, openEvent.Title, role);
    }

    public async Task RevokeMembershipAsync(int eventId, int userId)
    {
        await GetOpenEventAsync(eventId);
        var membership = await _eventMemberRepository.FindByEventAndUserAsync(eventId, userId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.MembershipNotFound, userId, eventId));

        _eventMemberRepository.Remove(membership);
        await _eventMemberRepository.SaveChangesAsync();
    }

    private async Task<Event> GetOpenEventAsync(int eventId)
    {
        var @event = await _eventRepository.FindByIdAsync(eventId)
            ?? throw new NotFoundException(string.Format(ResponseMessages.EventNotFound, eventId));

        if (@event.Status == EventStatus.Closed)
        {
            throw new ConflictException(
                string.Format(ResponseMessages.EventClosed, @event.Title),
                ErrorCodes.EventClosed);
        }

        return @event;
    }

    private async Task EnsureUserExistsAsync(int userId)
    {
        if (!await _userRepository.ExistsAsync(userId))
        {
            throw new NotFoundException(string.Format(ResponseMessages.UserNotFound, userId));
        }
    }

    private EventMember CreateMembership(int eventId, int userId, EventRole role)
    {
        return new EventMember
        {
            EventId = eventId,
            UserId = userId,
            Role = role,
            CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
        };
    }
}
